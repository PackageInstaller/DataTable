namespace VGame.YIUI.BattleJumpText
{
	public interface IJumpTextDurationStrategy
	{
		void ShowJumpText(JumpTextData data);

		void PlayEnd();

		void Release();

		void Destroy();
	}
}
