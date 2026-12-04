using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_All : TargetSelect
{
	public override ETargetSelectType selectType => ETargetSelectType.All;

	public override bool selectByUnit => true;

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
