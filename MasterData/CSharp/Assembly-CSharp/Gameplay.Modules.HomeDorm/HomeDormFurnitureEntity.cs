using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm;

public class HomeDormFurnitureEntity : AliveEntity
{
	public HomeDormFurnitureEntityData EntityData;

	private GameObject m_cameraLookAtGo;

	private Animator m_fbxAnimator;

	public override string className => "HomeDormFurnitureEntity";

	public int FurnitureId { get; set; }

	public int EntityId
	{
		get
		{
			if (EntityData != null)
			{
				return EntityData.entityId;
			}
			return 0;
		}
	}

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
		EntityData = data as HomeDormFurnitureEntityData;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(EntityData.OnGetModelPath().GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		AzurWorld.Instance.SetEntityAttachToNode(_bindHandle, "[Node-HomeDorm]");
		OnRestPos();
		CreateCameraLookAtGo();
		InitAnimationComponent();
		await base.InitCom(_token);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
	}

	public override void OnReset()
	{
		base.OnReset();
		Object.DestroyImmediate(m_cameraLookAtGo);
	}

	protected void OnRestPos()
	{
		if (EntityData != null && !(EntityData.ConfigFurniture == null) && EntityData.ConfigFurniture.pos.ToVector3(out var pos, out var rot))
		{
			SetPosition(pos);
			SetAngles(rot);
		}
	}

	protected void CreateCameraLookAtGo()
	{
		GameObject original = new GameObject("cameraLookAtGo");
		m_cameraLookAtGo = Object.Instantiate(original, transform.GetRawTransform());
		m_cameraLookAtGo.transform.Reset();
	}

	protected void InitAnimationComponent()
	{
		m_fbxAnimator = model.gameObject.GetComponentInChildren<Animator>();
	}

	public void OnResetRoleInteraction()
	{
	}

	public bool OnIsCanInteractionWithRole()
	{
		if (EntityData == null || EntityData.ConfigFurniture == null)
		{
			return false;
		}
		_ = EntityData.ConfigFurniture;
		return false;
	}

	public bool OnIsCanInteractionWithPlayer()
	{
		return false;
	}

	public string OnGetRoleAnimName()
	{
		if (!(EntityData?.ConfigFurniture).HasValue)
		{
			return "Idle";
		}
		if (!string.IsNullOrEmpty(EntityData.ConfigFurniture.interactIdleAnimateName))
		{
			return EntityData.ConfigFurniture.interactIdleAnimateName;
		}
		return "Idle";
	}

	public void OnSetAnimState(string animState)
	{
		if (EntityData.InteractionType != EDormInteractionType.None && !(m_fbxAnimator == null))
		{
			m_fbxAnimator.Play(animState, 0, 0f);
		}
	}
}
