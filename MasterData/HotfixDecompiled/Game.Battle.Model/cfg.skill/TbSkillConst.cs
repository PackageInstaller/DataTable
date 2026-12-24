namespace cfg.skill
{
	public class TbSkillConst : TableBase<CSkillConst>
	{
		private readonly CSkillConst _data;

		public override string NameSpace => "skill";

		public int PlayerFsm => ((CSkillConst)(_data)).PlayerFsm;

		public int BattleItemFsm => ((CSkillConst)(_data)).BattleItemFsm;

		public TbSkillConst(ByteBuf _buf)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() != (1)) ? 2 : 0);
					break;
				case 2:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				case 0:
					_data = CSkillConst.DeserializeCSkillConst((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CSkillConst)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CSkillConst)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
