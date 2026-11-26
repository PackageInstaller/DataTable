using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public abstract class RenderField : MonoManualUpdate
{
	public EWeatherGroup groupType;

	public int minLayer;

	public int maxLayer;

	public CommandBuffer[] commandBuffers;

	public override string ClassName => "RenderField";

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => true;

	protected override void OnEnable()
	{
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<RenderField, RenderFieldFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			InternalUpdate(Time.deltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			InternalUpdate(deltaTime);
		}
	}

	public override void ManualUpdate()
	{
		InternalUpdate(Time.deltaTime);
		ClearDirty();
	}

	protected override bool CheckDirty()
	{
		return true;
	}

	public virtual void InternalUpdate(float deltaTime)
	{
	}
}
