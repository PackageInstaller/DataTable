namespace IQIGame.Onigao.Logic;

public class BuffEffective
{
	public void InitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		OnInitProperty(rData, rTarget);
	}

	public void Active(BuffEffectContext rContext, BuffEffectData rConfig, int param)
	{
		OnActive(rContext, rConfig, param);
	}

	public void DeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
		OnDeActive(rContext, rConfig);
	}

	protected virtual void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
	}

	protected virtual void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
	}

	protected virtual void OnDeActive(BuffEffectContext rContext, BuffEffectData rConfig)
	{
	}
}
