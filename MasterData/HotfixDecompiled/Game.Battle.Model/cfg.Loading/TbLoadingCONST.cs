namespace cfg.Loading
{
	public class TbLoadingCONST : TableBase<CLoadingCONST>
	{
		private readonly CLoadingCONST _data;

		public override string NameSpace => "Loading";

		public int LoadingDefautWaitTime => ((CLoadingCONST)(_data)).LoadingDefautWaitTime;

		public string CultivationScheduleWatchSwitchLoading => ((CLoadingCONST)(_data)).CultivationScheduleWatchSwitchLoading;

		public string DormitoryCharacterSwitchLoading => ((CLoadingCONST)(_data)).DormitoryCharacterSwitchLoading;

		public string DefaultLoading => ((CLoadingCONST)(_data)).DefaultLoading;

		public TbLoadingCONST(ByteBuf _buf)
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
					_data = CLoadingCONST.DeserializeCLoadingCONST((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CLoadingCONST)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CLoadingCONST)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
