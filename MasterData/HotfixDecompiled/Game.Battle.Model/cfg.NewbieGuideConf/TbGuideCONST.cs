namespace cfg.NewbieGuideConf
{
	public class TbGuideCONST : TableBase<CGuideCONST>
	{
		private readonly CGuideCONST _data;

		public override string NameSpace => "NewbieGuideConf";

		public string PicturePointPrefabPath => ((CGuideCONST)(_data)).PicturePointPrefabPath;

		public string PictureFingerPrefabPath => ((CGuideCONST)(_data)).PictureFingerPrefabPath;

		public string CellBoxUnlockCells2000031 => ((CGuideCONST)(_data)).CellBoxUnlockCells2000031;

		public string CellBoxUnlockCells2000081 => ((CGuideCONST)(_data)).CellBoxUnlockCells2000081;

		public string CellBoxUnlockCells2000092 => ((CGuideCONST)(_data)).CellBoxUnlockCells2000092;

		public int CharacterUnlockCount => ((CGuideCONST)(_data)).CharacterUnlockCount;

		public int GuideTimeOutTime => ((CGuideCONST)(_data)).GuideTimeOutTime;

		public int GuideTimeOutClickCount => ((CGuideCONST)(_data)).GuideTimeOutClickCount;

		public string GuideReplayPanelName => ((CGuideCONST)(_data)).GuideReplayPanelName;

		public List<int> NeedReplayGuideIdList => ((CGuideCONST)(_data)).NeedReplayGuideIdList;

		public TbGuideCONST(ByteBuf _buf)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() != (1)) ? 0 : 1);
					break;
				case 1:
					_data = CGuideCONST.DeserializeCGuideCONST((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CGuideCONST)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CGuideCONST)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
