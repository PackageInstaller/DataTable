namespace cfg.MainInterface
{
	public class TbMainInterfaceCONST : TableBase<CMainInterfaceCONST>
	{
		private readonly CMainInterfaceCONST _data;

		public override string NameSpace => "MainInterface";

		public int CharacterPassingLimit => ((CMainInterfaceCONST)(_data)).CharacterPassingLimit;

		public int DayTimeToNight => ((CMainInterfaceCONST)(_data)).DayTimeToNight;

		public int NightTimeToDay => ((CMainInterfaceCONST)(_data)).NightTimeToDay;

		public int StoryID => ((CMainInterfaceCONST)(_data)).StoryID;

		public string DisplayInAnim => ((CMainInterfaceCONST)(_data)).DisplayInAnim;

		public string DisplayIdleAnim => ((CMainInterfaceCONST)(_data)).DisplayIdleAnim;

		public string DisplayOutAnim => ((CMainInterfaceCONST)(_data)).DisplayOutAnim;

		public float DisplayTouchExtraLength => ((CMainInterfaceCONST)(_data)).DisplayTouchExtraLength;

		public float AvatarDisplayIdleLength => ((CMainInterfaceCONST)(_data)).AvatarDisplayIdleLength;

		public int TouchLiveCharacterTips => ((CMainInterfaceCONST)(_data)).TouchLiveCharacterTips;

		public TbMainInterfaceCONST(ByteBuf _buf)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() == (1)) ? 2 : 0);
					break;
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				case 2:
					_data = CMainInterfaceCONST.DeserializeCMainInterfaceCONST((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CMainInterfaceCONST)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CMainInterfaceCONST)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
