namespace VGame.YIUI.PVPSelectCharacter
{
	public sealed class Item_State : Item_StateBase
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

		public void Update(string name, int value)
		{
			((TMP_Text)(((Item_StateBase)(this)).u_ComStatNameTextMeshProUGUI)).SetText((string)(name), (((byte)(1))) != 0);
			((TMP_Text)(((Item_StateBase)(this)).u_ComValueTextMeshProUGUI)).SetText((string)($"{value}"), (((byte)(1))) != 0);
		}
	}
}
