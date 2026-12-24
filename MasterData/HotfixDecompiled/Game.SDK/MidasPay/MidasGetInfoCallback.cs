namespace MidasPay
{
	public interface MidasGetInfoCallback
	{
		void GetInfoFinished(string type, int retCode, string json);
	}
}
