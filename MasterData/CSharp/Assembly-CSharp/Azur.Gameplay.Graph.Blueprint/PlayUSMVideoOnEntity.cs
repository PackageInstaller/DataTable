using CriWare;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 物件播放USM视频", 0)]
[Category("世界/玩法")]
[Description("控制玩法物件的CriManaMovieController")]
public class PlayUSMVideoOnEntity : BasePlayableFlowNode
{
	private enum EVideoState
	{
		Idle,
		FadeIn_Play,
		Play,
		FadeOut_Play
	}

	private ValueInput<EntityHandle> m_EntityInput;

	private ValueInput<string> m_MoviePathInput;

	private ValueInput<bool> m_LoopInput;

	private FlowOutput m_Out;

	private CriManaMovieController m_CachedController;

	private int m_CachedEntityId;

	private Renderer m_TargetRenderer;

	private ValueInput<float> m_FadeInTimeInput;

	private ValueInput<float> m_FadeOutTimeInput;

	[Name("是否为皮影戏(21.5:9)", 0)]
	public bool m_IsShadowPlay;

	private EVideoState m_VideoState;

	private float m_CurTransparency;

	private float m_SpeedAlpha;

	private string m_CurPath;

	private Material m_VideoMaterial;

	private static readonly int s_TransparencyId = Shader.PropertyToID("_Transparency");

	private static readonly Vector2 s_ShadowTiling = new Vector2(1f, 2.389f);

	private static readonly Vector2 s_NormalTiling = new Vector2(1f, 1f);

	protected override void RegisterPorts()
	{
		AddFlowInput("播放", OnPlay);
		AddFlowInput("停止", OnStopVideo);
		m_EntityInput = AddValueInput<EntityHandle>("Entity");
		m_MoviePathInput = AddValueInput<string>("视频路径");
		m_LoopInput = AddValueInput<bool>("是否循环");
		m_FadeInTimeInput = AddValueInput<float>("淡入时间");
		m_FadeOutTimeInput = AddValueInput<float>("淡出时间");
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_CachedController = null;
		m_CachedEntityId = 0;
		m_VideoState = EVideoState.Idle;
		m_VideoMaterial = null;
		m_CurPath = null;
	}

	protected override void OnUpdate(float deltaTime)
	{
		switch (m_VideoState)
		{
		case EVideoState.FadeIn_Play:
			m_CurTransparency -= m_SpeedAlpha * deltaTime;
			if (m_CurTransparency <= 0f)
			{
				m_CurTransparency = 0f;
				ApplyTransparency(0f);
				SetState(EVideoState.Play);
			}
			else
			{
				ApplyTransparency(m_CurTransparency);
			}
			break;
		case EVideoState.FadeOut_Play:
			m_CurTransparency += m_SpeedAlpha * deltaTime;
			if (m_CurTransparency >= 1f)
			{
				m_CurTransparency = 1f;
				ApplyTransparency(1f);
				FinalizeStop();
				SetState(EVideoState.Idle);
			}
			else
			{
				ApplyTransparency(m_CurTransparency);
			}
			break;
		}
		if (m_VideoState != EVideoState.FadeIn_Play && m_VideoState != EVideoState.FadeOut_Play)
		{
			StopUpdateRunning();
		}
	}

	private void OnPlay(Flow f)
	{
		CriManaMovieController movieController = GetMovieController();
		if (movieController == null)
		{
			m_Out.Call(f);
			return;
		}
		string value = m_MoviePathInput.value;
		bool value2 = m_LoopInput.value;
		if (m_VideoState == EVideoState.Idle || !IsSamePath(value, m_CurPath))
		{
			if (!string.IsNullOrEmpty(value))
			{
				movieController.Stop();
				movieController.player.SetFile(null, value);
			}
			movieController.loop = value2;
			movieController.player.PrepareForRendering();
			movieController.Play();
			m_CurPath = value;
			m_VideoMaterial = GetVideoMaterial(movieController);
			if (m_IsShadowPlay && m_VideoMaterial != null)
			{
				m_VideoMaterial.mainTextureScale = s_ShadowTiling;
			}
			m_CurTransparency = 1f;
			ApplyTransparency(1f);
		}
		EnterFadeIn();
		m_Out.Call(f);
	}

	private void OnStopVideo(Flow f)
	{
		if (GetMovieController() == null)
		{
			m_Out.Call(f);
			return;
		}
		if (m_VideoState == EVideoState.Idle)
		{
			m_Out.Call(f);
			return;
		}
		EnterFadeOut();
		m_Out.Call(f);
	}

	private void EnterFadeIn()
	{
		float value = m_FadeInTimeInput.value;
		if (value <= 0f)
		{
			m_CurTransparency = 0f;
			ApplyTransparency(0f);
			SetState(EVideoState.Play);
		}
		else
		{
			m_SpeedAlpha = 1f / value;
			SetState(EVideoState.FadeIn_Play);
			StartUpdateRunning();
		}
	}

	private void EnterFadeOut()
	{
		float value = m_FadeOutTimeInput.value;
		if (value <= 0f)
		{
			m_CurTransparency = 1f;
			ApplyTransparency(1f);
			FinalizeStop();
			SetState(EVideoState.Idle);
		}
		else
		{
			m_SpeedAlpha = 1f / value;
			SetState(EVideoState.FadeOut_Play);
			StartUpdateRunning();
		}
	}

	private void SetState(EVideoState state)
	{
		if (m_VideoState != state)
		{
			m_VideoState = state;
		}
	}

	private bool IsSamePath(string a, string b)
	{
		return string.Equals(a, b);
	}

	private void ApplyTransparency(float transparency)
	{
		if (m_VideoMaterial != null)
		{
			m_VideoMaterial.SetFloat(s_TransparencyId, transparency);
		}
	}

	private void FinalizeStop()
	{
		if (m_CachedController != null)
		{
			m_CachedController.Stop();
		}
		if (m_IsShadowPlay && m_VideoMaterial != null)
		{
			m_VideoMaterial.mainTextureScale = s_NormalTiling;
		}
	}

	private Material GetVideoMaterial(CriManaMovieController controller)
	{
		if (controller == null)
		{
			return null;
		}
		return controller.material;
	}

	private CriManaMovieController GetMovieController()
	{
		EntityHandle value = m_EntityInput.value;
		if (value == null)
		{
			value = entity;
		}
		if (value == null || !value.IsValid())
		{
			return null;
		}
		AliveEntity aliveEntity = value.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.data == null)
		{
			return null;
		}
		int entityId = aliveEntity.data.entityId;
		if (m_CachedController != null && m_CachedEntityId == entityId)
		{
			return m_CachedController;
		}
		RelativeTransform transform = aliveEntity.data.transform;
		if (transform == null)
		{
			return null;
		}
		CriManaMovieController componentInChildren = transform.gameObject.GetComponentInChildren<CriManaMovieController>(includeInactive: true);
		if (componentInChildren == null)
		{
			return null;
		}
		m_CachedController = componentInChildren;
		m_CachedEntityId = entityId;
		CacheTargetRenderer(componentInChildren);
		return componentInChildren;
	}

	private void CacheTargetRenderer(CriManaMovieController controller)
	{
		Renderer renderer = controller.target;
		if (renderer == null)
		{
			renderer = controller.GetComponent<Renderer>();
		}
		m_TargetRenderer = renderer;
	}
}
