using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_WorldDirection : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public EWorldDirection direction;

		public override void OnReset()
		{
			base.OnReset();
			direction = EWorldDirection.None;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		if (rData.param.Count > 0)
		{
			ConfigData configData = ClassPool.Get<ConfigData>();
			configData.direction = (EWorldDirection)(1 << rData.param.get_Item(0));
			rData.userData = configData;
		}
	}
}
