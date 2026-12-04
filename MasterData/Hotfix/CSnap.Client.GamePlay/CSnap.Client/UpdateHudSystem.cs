using CSnap.Core;
using Entitas;

namespace CSnap.Client;

internal class UpdateHudSystem : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem
{
	protected override uint ExecuteFrameInterval => 1u;

	public UpdateHudSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AnyOfTags(1);
	}

	protected override bool ExecuteRollback()
	{
		return false;
	}

	public override void Execute()
	{
		XSingleton<HudDataManager>.Instance.Tick(GetWorld(), DeltaTime);
		if (MonoSingleton<UIViewManager>.HasInstance())
		{
			MonoSingleton<UIViewManager>.Instance.Tick(GetWorld(), DeltaTime);
		}
	}

	public void MonoUpdate(float deltaTime)
	{
		if (MonoSingleton<UIViewManager>.HasInstance())
		{
			MonoSingleton<UIViewManager>.Instance.MonoTick(GetWorld(), deltaTime);
		}
	}
}
