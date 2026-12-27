namespace OrderManagement
{
    public interface IEmailSender
    {
        void SendConfirmation(string email);
    }
}
