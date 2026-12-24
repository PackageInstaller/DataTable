namespace cfg.Energy
{
	public class TbEnergyConst : TableBase<CEnergyConst>
	{
		private readonly CEnergyConst _data;

		public override string NameSpace => "Energy";

		public int UpperLimit => ((cfg.Energy.CEnergyConst)(_data)).UpperLimit;

		public int CycleMinutes => ((cfg.Energy.CEnergyConst)(_data)).CycleMinutes;

		public int CompensateItem => ((cfg.Energy.CEnergyConst)(_data)).CompensateItem;

		public int CompensateItemCnt => ((cfg.Energy.CEnergyConst)(_data)).CompensateItemCnt;

		public TbEnergyConst(ByteBuf _buf)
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
					num = ((((ByteBuf)(_buf)).ReadSize() != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
					break;
				case 1:
					_data = cfg.Energy.CEnergyConst.DeserializeCEnergyConst((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Energy.CEnergyConst)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Energy.CEnergyConst)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
