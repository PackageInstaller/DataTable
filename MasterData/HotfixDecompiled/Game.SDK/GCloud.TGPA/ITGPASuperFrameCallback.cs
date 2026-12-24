namespace GCloud.TGPA
{
	public interface ITGPASuperFrameCallback
	{
		void IsSupported(int abilityType, int status, string param);

		void SwitchStateChange(int abilityType, int state, string param);
	}
}
