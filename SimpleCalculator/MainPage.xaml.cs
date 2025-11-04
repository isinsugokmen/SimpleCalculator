namespace SimpleCalculator; // Proje adınla aynı olmalı

public partial class MainPage : ContentPage
{
    // Hesap makinesinin "hafızası" için değişkenlere ihtiyacımız var.
    private double firstNumber;
    private string operation;

    public MainPage()
    {
        InitializeComponent();
    }

    // 1. Add, Subtract, Multiply, Divide butonlarından BİRİNE basıldığında bu çalışacak.
    private void OnOperationClicked(object sender, EventArgs e)
    {
        try
        {
            // Hangi butona basıldığını 'sender' ile anlıyoruz
            Button button = (Button)sender;
            operation = button.Text; // "Add", "Subtract" vb.

            // 1. Adım: İlk sayıyı Entry'den al ve hafızaya kaydet
            firstNumber = double.Parse(NumberEntry.Text);

            // 2. Adım: İkinci sayının girilmesi için Entry'yi temizle
            NumberEntry.Text = string.Empty;
        }
        catch (Exception ex)
        {
            // Kullanıcı sayı yerine harf girdiyse vs.
            ResultLabel.Text = "Hata!";
        }
    }

    // 2. "Equals" butonuna basıldığında bu çalışacak.
    private void OnEqualsClicked(object sender, EventArgs e)
    {
        try
        {
            // 3. Adım: İkinci sayıyı Entry'den al
            double secondNumber = double.Parse(NumberEntry.Text);
            double result = 0;

            // 4. Adım: Hafızadaki 'operation' bilgisine göre işlemi yap
            switch (operation)
            {
                case "Add":
                    result = firstNumber + secondNumber;
                    break;
                case "Subtract":
                    result = firstNumber - secondNumber;
                    break;
                case "Multiply":
                    result = firstNumber * secondNumber;
                    break;
                case "Divide":
                    // Sıfıra bölme hatasını kontrol et!
                    if (secondNumber == 0)
                    {
                        ResultLabel.Text = "Sıfıra bölünemez";
                        return; // Fonksiyonu bitir
                    }
                    result = firstNumber / secondNumber;
                    break;
            }

            // 5. Adım: Sonucu Label'da göster
            ResultLabel.Text = result.ToString();

            // "Tekrar tekrar" yapılabilmesi için sonucu Entry'ye de yazabiliriz,
            // böylece yeni işlemlere bu sonuçla devam edilebilir.
            NumberEntry.Text = result.ToString();
        }
        catch (Exception ex)
        {
            ResultLabel.Text = "Hata!";
        }
    }
}