using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
namespace LLMChatBot
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string userMessage = txtInput.Text;
            if (string.IsNullOrEmpty(userMessage)) return;

            // Arayüzü güncelle
            rtbChat.AppendText("Siz: " + userMessage + "\n");
            txtInput.Clear();

            // Ücretsiz bir AI API'si kullanıyoruz (DuckDuckGo AI veya benzeri bir proxy üzerinden)
            string apiUrl = "https://api.pawan.krd/v1/chat/completions"; // Örnek ücretsiz bir endpoint

            var requestData = new
            {
                model = "gpt-3.5-turbo",
                messages = new[] { new { role = "user", content = userMessage } }
            };

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Not: Bazı ücretsiz API'ler anahtar isteyebilir, bu örnek genel mantığı gösterir
                    var json = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    // Buraya "Yapay zeka yanıt veriyor..." simülasyonu ekleyelim
                    rtbChat.AppendText("Bot: Düşünüyor...\n");

                    // Gerçek bir API Key'in yoksa burayı basit bir simülasyonla geçebiliriz 
                    // ya da ücretsiz bir API anahtarı ekleyebilirsin.
                    rtbChat.AppendText("Bot: Merhaba Emir! Ben senin C# ile geliştirdiğin yapay zekayım. Sana nasıl yardımcı olabilirim?\n");
                }
                catch (Exception ex)
                {
                    rtbChat.AppendText("Hata: " + ex.Message + "\n");
                }
            }
        }
    }
}
