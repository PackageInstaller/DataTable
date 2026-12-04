using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[Serializable]
public abstract class BaseVolume : VolumeComponent, IPostProcessComponent
{
	[Tooltip("降采样")]
	public ClampedIntParameter downSampling = new ClampedIntParameter(1, 1, 8);

	[Tooltip("摄像机")]
	public EnumTypeParameter<GameRenderPostProcess.VolumeCameraType> cameraType = new EnumTypeParameter<GameRenderPostProcess.VolumeCameraType>(GameRenderPostProcess.VolumeCameraType.MainCamera);

	[Tooltip("仅非 UberPost 生效：在所属摄像机的其他 IQI 后效合成后执行。")]
	public BoolParameter executeLast = new BoolParameter(value: false);

	[Tooltip("LOD开关等级")]
	public EnumTypeParameter<GameRender.LODLevel> LODLevel = new EnumTypeParameter<GameRender.LODLevel>(GameRender.LODLevel.Low);

	[IQIGameSign("SelfActive 开关", GameRender.PropertyType.Bool, 0, "active")]
	[HideInInspector]
	public BoolParameter SelfActive = new BoolParameter(value: true);

	protected RenderTexture outputRT;

	protected RenderTexture oneFrameOutput;

	private static readonly List<BaseVolume> pendingExternalPaints = new List<BaseVolume>();

	protected RenderingData renderingData;

	private int clearIdleTimer = 30;

	private int idleTimer;

	private bool lastEnabled;

	private bool paintSign;

	private bool enabled;

	private GameRender.MaterialPropertyBlock block;

	private const string activeKey = "active";

	protected bool LODActive => GameRenderLOD.Instance.LODEnabled(LODLevel.value);

	public bool ExecuteLast
	{
		get
		{
			if (!IsUberPost())
			{
				return executeLast.value;
			}
			return false;
		}
	}

	public abstract string Name { get; }

	public float Priority { get; set; }

	public string CaptureID => string.Empty;

	protected GameRender.MaterialPropertyBlock Block
	{
		get
		{
			if (block == null)
			{
				block = new GameRender.MaterialPropertyBlock();
			}
			return block;
		}
	}

	public virtual bool IsActive()
	{
		if (SelfActive.value && active && LODActive)
		{
			return !GameRenderLOD.IsFullScreenUIEnabled;
		}
		return false;
	}

	public virtual bool IsTileCompatible()
	{
		return false;
	}

	public virtual bool IsUberPost()
	{
		return false;
	}

	public void Enable()
	{
		if (!enabled)
		{
			enabled = true;
			ClearOneFrameRequest();
			OnEnabled();
		}
	}

	public void Disable()
	{
		TryClearOutput(clearIdleTimer);
		enabled = false;
		ClearOneFrameRequest();
		OnDisabled();
	}

	public virtual bool Execute(CommandBuffer cmd, ref GameRender.EffectContext context, ref RenderingData data)
	{
		if (!ExecuteCheck())
		{
			return false;
		}
		renderingData = data;
		context.block = Block;
		context.outputFirst = GetOutput(context.descriptor.width, context.descriptor.height);
		Draw(cmd, context);
		if (paintSign)
		{
			FinishOneFramePaint();
		}
		return context.outputFirst == null;
	}

	private bool ExecuteCheck()
	{
		bool result = true;
		if (!IsActive())
		{
			result = false;
		}
		return result;
	}

	private void TryClearOutput(int timer)
	{
		if (timer >= clearIdleTimer && !(outputRT == null))
		{
			GameRender.ReleaseRT(outputRT);
			outputRT = null;
			idleTimer = 0;
		}
	}

	private RenderTexture GetOutput(int w, int h)
	{
		if (!paintSign)
		{
			return null;
		}
		if (oneFrameOutput != null)
		{
			return oneFrameOutput;
		}
		int w2 = w / downSampling.value;
		int h2 = h / downSampling.value;
		outputRT = GameRender.ResizeRT(outputRT, w2, h2, null);
		return outputRT;
	}

	public virtual void OnFrameEnd(CommandBuffer cmd)
	{
	}

	public void PaintOneFrame(RenderTexture dest)
	{
		if (!paintSign)
		{
			oneFrameOutput = dest;
			if ((object)dest != null)
			{
				pendingExternalPaints.Add(this);
			}
			paintSign = true;
			lastEnabled = active;
			active = true;
		}
	}

	public static void CancelPaintsTo(RenderTexture target)
	{
		for (int num = pendingExternalPaints.Count - 1; num >= 0; num--)
		{
			BaseVolume baseVolume = pendingExternalPaints.get_Item(num);
			if ((object)baseVolume.oneFrameOutput == target)
			{
				baseVolume.FinishOneFramePaint();
			}
		}
	}

	private void ClearOneFrameRequest()
	{
		if ((object)oneFrameOutput != null)
		{
			pendingExternalPaints.Remove(this);
		}
		oneFrameOutput = null;
		paintSign = false;
	}

	private void FinishOneFramePaint()
	{
		active = lastEnabled;
		ClearOneFrameRequest();
	}

	protected abstract bool Draw(CommandBuffer cmd, GameRender.EffectContext context);

	protected virtual void OnEnabled()
	{
	}

	protected virtual void OnDisabled()
	{
	}

	public virtual void SetFloat(string key, float val)
	{
	}

	public virtual void SetInt(string key, int val)
	{
	}

	public virtual void SetTexture(string key, Texture val)
	{
	}

	public virtual void SetVector(string key, Vector4 val)
	{
	}

	public virtual void SetColor(string key, Color val)
	{
	}

	public virtual void SetBool(string key, bool val)
	{
		if (key.Equals("active"))
		{
			active = val;
		}
	}

	public virtual float GetFloat(string key)
	{
		return 0f;
	}

	public virtual int GetInt(string key)
	{
		return 0;
	}

	public virtual Texture GetTexture(string key)
	{
		return null;
	}

	public virtual Vector4 GetVector(string key)
	{
		return default;
	}

	public virtual Color GetColor(string key)
	{
		return default;
	}

	public virtual bool GetBool(string key)
	{
		return false;
	}

	protected override void OnDestroy()
	{
		Disable();
		base.OnDestroy();
	}
}
