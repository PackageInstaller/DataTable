namespace VGame.YIUI.Common
{
	public sealed class Tips_UnlockCondition : Tips_UnlockConditionBase
	{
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

		public void SetData(string content)
		{
			((TMP_Text)(((Tips_UnlockConditionBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetText((string)(content), (((byte)(1))) != 0);
		}
	}
}
