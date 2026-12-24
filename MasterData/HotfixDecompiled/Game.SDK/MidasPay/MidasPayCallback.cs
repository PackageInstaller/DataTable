namespace MidasPay
{
	public interface MidasPayCallback
	{
		void OnMidasLoginExpired();

		void OnMidasPayFinished(APMidasResponse result);
	}
}
