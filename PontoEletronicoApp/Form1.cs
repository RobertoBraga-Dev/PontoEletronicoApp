using System;
using System.Drawing;
using System.Windows.Forms;

namespace PontoEletronicoApp
{
    public partial class Form1 : Form
    {
        private DateTimePicker dtpMesAno;
        private Button btnMesAnterior;
        private Button btnMesProximo;
        private CheckBox chkFeriadosDF;
        private DateTimePicker dtpEntrada1Base;
        private DateTimePicker dtpSaida1Base;
        private DateTimePicker dtpEntrada2Base;
        private DateTimePicker dtpSaida2Base;
        private Button btnGerarExemplo;
        private DataGridView dgvFolhaPonto;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            ConfigurarInterface();
            GerarFolhaPonto();
        }

        private void ConfigurarInterface()
        {
            this.Text = "Gerador de Folha de Ponto - Feriados Nacionais e DF";
            this.Size = new Size(1080, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            Panel panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.FromArgb(240, 243, 246),
                Padding = new Padding(10)
            };
            this.Controls.Add(panelTop);

            // Controles de Mês/Ano e Botões de Avançar/Retroceder
            Label lblMesAno = new Label { Text = "Mês/Ano:", AutoSize = true, Location = new Point(15, 10) };

            btnMesAnterior = new Button
            {
                Text = "<",
                Location = new Point(15, 30),
                Width = 30,
                Height = 27,
                FlatStyle = FlatStyle.Flat
            };
            btnMesAnterior.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnMesAnterior.Click += (s, e) =>
            {
                dtpMesAno.Value = dtpMesAno.Value.AddMonths(-1);
            };

            // Define dinamicamente o mês anterior à data atual do sistema
            DateTime mesAnterior = DateTime.Now.AddMonths(-1);

            dtpMesAno = new DateTimePicker
            {
                CustomFormat = "MM/yyyy",
                Format = DateTimePickerFormat.Custom,
                Location = new Point(48, 31),
                Width = 85,
                Value = new DateTime(mesAnterior.Year, mesAnterior.Month, 1)
            };
            dtpMesAno.ValueChanged += (s, e) => GerarFolhaPonto();

            btnMesProximo = new Button
            {
                Text = ">",
                Location = new Point(136, 30),
                Width = 30,
                Height = 27,
                FlatStyle = FlatStyle.Flat
            };
            btnMesProximo.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btnMesProximo.Click += (s, e) =>
            {
                dtpMesAno.Value = dtpMesAno.Value.AddMonths(1);
            };

            // Horários Base
            Label lblEntrada1 = new Label { Text = "Entrada 1:", AutoSize = true, Location = new Point(185, 10) };
            dtpEntrada1Base = CriarTimePicker("09:00", new Point(185, 30));

            Label lblSaida1 = new Label { Text = "Saída 1:", AutoSize = true, Location = new Point(275, 10) };
            dtpSaida1Base = CriarTimePicker("12:00", new Point(275, 30));

            Label lblEntrada2 = new Label { Text = "Entrada 2:", AutoSize = true, Location = new Point(365, 10) };
            dtpEntrada2Base = CriarTimePicker("14:00", new Point(365, 30));

            Label lblSaida2 = new Label { Text = "Saída 2:", AutoSize = true, Location = new Point(455, 10) };
            dtpSaida2Base = CriarTimePicker("19:00", new Point(455, 30));

            // Filtro de Feriados do Distrito Federal (ex.: 30/11 - Dia do Evangélico)
            chkFeriadosDF = new CheckBox
            {
                Text = "Feriados DF",
                Checked = true,
                AutoSize = true,
                Location = new Point(548, 34)
            };
            chkFeriadosDF.CheckedChanged += (s, e) => GerarFolhaPonto();

            // Botão Gerar Aleatório
            btnGerarExemplo = new Button
            {
                Text = "🎲 Gerar Exemplo Rápido",
                Location = new Point(650, 29),
                Width = 180,
                Height = 30,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGerarExemplo.FlatAppearance.BorderSize = 0;
            btnGerarExemplo.Click += (s, e) => GerarFolhaPonto();

            panelTop.Controls.AddRange(new Control[] {
                lblMesAno, btnMesAnterior, dtpMesAno, btnMesProximo,
                lblEntrada1, dtpEntrada1Base,
                lblSaida1, dtpSaida1Base,
                lblEntrada2, dtpEntrada2Base,
                lblSaida2, dtpSaida2Base,
                chkFeriadosDF,
                btnGerarExemplo
            });

            dgvFolhaPonto = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            dgvFolhaPonto.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 235, 156);
            dgvFolhaPonto.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvFolhaPonto.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvFolhaPonto.ColumnHeadersHeight = 35;

            ConfigurarColunasDataGrid();
            this.Controls.Add(dgvFolhaPonto);
            dgvFolhaPonto.BringToFront();
        }

        private DateTimePicker CriarTimePicker(string horaPadrao, Point posicao)
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true,
                Location = posicao,
                Width = 75,
                Value = DateTime.ParseExact(horaPadrao, "HH:mm", null)
            };
        }

        private void ConfigurarColunasDataGrid()
        {
            dgvFolhaPonto.Columns.Clear();
            dgvFolhaPonto.Columns.Add("Dia", "Dia");
            dgvFolhaPonto.Columns.Add("DiaSemana", "Dia S.");
            dgvFolhaPonto.Columns.Add("Entrada1", "Entrada 1");
            dgvFolhaPonto.Columns.Add("Saida1", "Saída 1");
            dgvFolhaPonto.Columns.Add("Entrada2", "Entrada 2");
            dgvFolhaPonto.Columns.Add("Saida2", "Saída 2");
            dgvFolhaPonto.Columns.Add("CargaLiquida", "Carga Líquida");
            dgvFolhaPonto.Columns.Add("Observacao", "Observação / Situação");

            foreach (DataGridViewColumn col in dgvFolhaPonto.Columns)
            {
                if (col.Name != "Observacao")
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private DateTime ObterPascoa(int ano)
        {
            int a = ano % 19;
            int b = ano / 100;
            int c = ano % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int mes = (h + l - 7 * m + 114) / 31;
            int dia = ((h + l - 7 * m + 114) % 31) + 1;
            return new DateTime(ano, mes, dia);
        }

        private string ObterFeriadoNacional(DateTime data)
        {
            int ano = data.Year;
            int mes = data.Month;
            int dia = data.Day;

            if (mes == 1 && dia == 1) return "Confraternização Universal";
            if (mes == 4 && dia == 21) return "Tiradentes";
            if (mes == 5 && dia == 1) return "Dia do Trabalho";
            if (mes == 9 && dia == 7) return "Independência do Brasil";
            if (mes == 10 && dia == 12) return "Nossa Sra. Aparecida";
            if (mes == 11 && dia == 2) return "Finados";
            if (mes == 11 && dia == 15) return "Proclamação da República";
            if (mes == 11 && dia == 20) return "Dia da Consciência Negra";
            if (mes == 12 && dia == 25) return "Natal";

            DateTime pascoa = ObterPascoa(ano);
            if (data == pascoa.AddDays(-47)) return "Carnaval";
            if (data == pascoa.AddDays(-2)) return "Paixão de Cristo";
            if (data == pascoa.AddDays(60)) return "Corpus Christi";

            return null;
        }

        private string ObterFeriadoDistritalDF(DateTime data)
        {
            if (data.Month == 11 && data.Day == 30)
                return "Dia do Evangélico (DF)";

            return null;
        }

        private int SortearOffsetSemConflito(TimeSpan baseHora, int minOffset, int maxOffset, int? minutoProibido, int ultimoOffset)
        {
            int candidatas = 0;
            int?[] opcoes = new int?[maxOffset - minOffset];

            for (int offset = minOffset; offset < maxOffset; offset++)
            {
                TimeSpan candidato = baseHora.Add(TimeSpan.FromMinutes(offset));
                bool conflitaMinuto = minutoProibido.HasValue && candidato.Minutes == minutoProibido.Value;
                if (!conflitaMinuto)
                {
                    opcoes[candidatas++] = offset;
                }
            }

            if (candidatas == 0)
                return Math.Max(minOffset, random.Next(minOffset, maxOffset));

            int escolha;
            if (candidatas > 1)
            {
                int tentativa = 0;
                do
                {
                    escolha = opcoes[random.Next(0, candidatas)]!.Value;
                    tentativa++;
                } while (escolha == ultimoOffset && tentativa < 6);
            }
            else
            {
                escolha = opcoes[0]!.Value;
            }

            return escolha;
        }

        private void GerarFolhaPonto()
        {
            if (dgvFolhaPonto == null) return;

            dgvFolhaPonto.SuspendLayout();
            dgvFolhaPonto.Rows.Clear();

            int ano = dtpMesAno.Value.Year;
            int mes = dtpMesAno.Value.Month;
            int diasNoMes = DateTime.DaysInMonth(ano, mes);

            TimeSpan ent1Base = dtpEntrada1Base.Value.TimeOfDay;
            TimeSpan sai1Base = dtpSaida1Base.Value.TimeOfDay;
            TimeSpan ent2Base = dtpEntrada2Base.Value.TimeOfDay;
            TimeSpan sai2Base = dtpSaida2Base.Value.TimeOfDay;

            int ultimoEnt1 = -1, ultimoSai1 = -1, ultimoEnt2 = -1, ultimoSai2 = -1;

            for (int dia = 1; dia <= diasNoMes; dia++)
            {
                DateTime dataAtual = new DateTime(ano, mes, dia);
                string diaStr = dataAtual.ToString("dd/MM");
                string diaSemana = dataAtual.ToString("ddd").ToUpper().Replace(".", "");

                // Fins de Semana (Cinza Claro)
                if (dataAtual.DayOfWeek == DayOfWeek.Saturday || dataAtual.DayOfWeek == DayOfWeek.Sunday)
                {
                    int indexFimSemana = dgvFolhaPonto.Rows.Add(diaStr, diaSemana, "—", "—", "—", "—", "—", "Repouso Semanal Remunerado");
                    dgvFolhaPonto.Rows[indexFimSemana].DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                    dgvFolhaPonto.Rows[indexFimSemana].DefaultCellStyle.ForeColor = Color.DimGray;
                    continue;
                }

                // Feriados Nacionais e Distritais (DF)
                string nomeFeriado = ObterFeriadoNacional(dataAtual);
                if (nomeFeriado == null && chkFeriadosDF.Checked)
                {
                    nomeFeriado = ObterFeriadoDistritalDF(dataAtual);
                }

                if (nomeFeriado != null)
                {
                    int indexFeriado = dgvFolhaPonto.Rows.Add(diaStr, diaSemana, "—", "—", "—", "—", "—", $"CÓD. 4 - FERIADO: {nomeFeriado} (Assinar Linha)");
                    dgvFolhaPonto.Rows[indexFeriado].DefaultCellStyle.BackColor = Color.FromArgb(255, 238, 238);
                    dgvFolhaPonto.Rows[indexFeriado].DefaultCellStyle.ForeColor = Color.FromArgb(160, 0, 0);
                    continue;
                }

                // 1. Entrada 1: a partir do horário base (0 a 6 min)
                int mEnt1 = SortearOffsetSemConflito(ent1Base, 0, 7, null, ultimoEnt1);
                TimeSpan ent1 = ent1Base.Add(TimeSpan.FromMinutes(mEnt1));

                // 2. Saída 1 (almoço): a partir do horário base (0 a 5 min)
                int mSai1 = SortearOffsetSemConflito(sai1Base, 0, 6, null, ultimoSai1);
                TimeSpan sai1 = sai1Base.Add(TimeSpan.FromMinutes(mSai1));

                // 3. Entrada 2 (retorno almoço): minutos != Saída 1.Minutes
                int mEnt2 = SortearOffsetSemConflito(ent2Base, 0, 6, sai1.Minutes, ultimoEnt2);
                TimeSpan ent2 = ent2Base.Add(TimeSpan.FromMinutes(mEnt2));

                // 4. Cálculo para carga líquida >= 8h e Saída 2 >= Saída 2 base, com sai2.Minutes != ent1.Minutes
                TimeSpan manha = sai1 - ent1;
                TimeSpan noiteMinima = TimeSpan.FromHours(8) - manha;

                int mSai2 = 0;
                TimeSpan sai2 = TimeSpan.Zero;
                bool encontrouSai2Valida = false;

                for (int tentativa = 0; tentativa < 15; tentativa++)
                {
                    int candidatoOffset = SortearOffsetSemConflito(sai2Base, 1, 11, ent1.Minutes, ultimoSai2);
                    TimeSpan candidataHora = ent2 + noiteMinima + TimeSpan.FromMinutes(candidatoOffset);
                    if (candidataHora < sai2Base)
                        candidataHora = sai2Base.Add(TimeSpan.FromMinutes(candidatoOffset));

                    if (candidataHora.Minutes != ent1.Minutes && candidatoOffset != ultimoSai2)
                    {
                        mSai2 = candidatoOffset;
                        sai2 = candidataHora;
                        encontrouSai2Valida = true;
                        break;
                    }
                }

                if (!encontrouSai2Valida)
                {
                    mSai2 = random.Next(1, 11);
                    sai2 = ent2 + noiteMinima + TimeSpan.FromMinutes(mSai2);
                    if (sai2 < sai2Base)
                        sai2 = sai2Base.Add(TimeSpan.FromMinutes(mSai2));

                    if (sai2.Minutes == ent1.Minutes)
                        sai2 = sai2.Add(TimeSpan.FromMinutes(1));
                }

                ultimoEnt1 = mEnt1;
                ultimoSai1 = mSai1;
                ultimoEnt2 = mEnt2;
                ultimoSai2 = mSai2;

                TimeSpan cargaTotal = manha + (sai2 - ent2);
                string cargaFormatada = $"{Math.Floor(cargaTotal.TotalHours)}h{cargaTotal.Minutes:D2}min";

                dgvFolhaPonto.Rows.Add(
                    diaStr,
                    diaSemana,
                    ent1.ToString(@"hh\:mm"),
                    sai1.ToString(@"hh\:mm"),
                    ent2.ToString(@"hh\:mm"),
                    sai2.ToString(@"hh\:mm"),
                    cargaFormatada,
                    "Orgânico ( Válido )"
                );
            }

            dgvFolhaPonto.ResumeLayout();
        }
    }
}