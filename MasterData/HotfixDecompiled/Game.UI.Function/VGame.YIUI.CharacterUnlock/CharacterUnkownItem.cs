namespace VGame.YIUI.CharacterUnlock
{
	public sealed class CharacterUnkownItem : CharacterUnkownItemBase
	{
		private const int UnopenHintID = 300766;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventClickCharacterAction()
		{
			string text = YIUIL10N.GetText((300766));
			int num = 0;
			int num2 = 0;
			TraceRt.ViewEnter((265979893));
			UIHelper.ShowTips((string)(text), (TipsMode)(num), (num2));
			TraceRt.ViewExit();
		}
	}
}
