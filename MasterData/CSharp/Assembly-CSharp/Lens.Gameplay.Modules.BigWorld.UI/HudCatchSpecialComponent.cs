using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudCatchSpecialComponent : HudSubBaseComponent
{
	private bool? m_AnimationVisible;

	private bool? m_EntityVisible;

	private Animation m_Animation;

	private GameObject m_AnimRoot;

	private GameObject m_Vx;

	private HudComponent m_HudComponent;

	private AliveHandler m_AliveHandler;

	public override void Reset2Cache()
	{
		m_AliveHandler?.RemoveOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
		m_AliveHandler = null;
		m_AnimationVisible = null;
		m_EntityVisible = null;
		m_Animation?.Stop();
		if (m_Animation != null)
		{
			m_Animation.enabled = false;
		}
		m_AnimRoot?.SetActive(value: false);
		m_Animation = null;
		m_AnimRoot = null;
		m_Vx?.SetActive(value: false);
		m_Vx = null;
		m_HudComponent = null;
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		m_AliveHandler?.RemoveOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
		base.Init(view);
		m_AliveHandler = (view?.userToken as IHudSysViewToken)?.owner?.GetEntity<AliveEntity>()?.handler;
		m_AliveHandler?.AddOnShowActiveChangeHandler(OnOwnerShowActiveChanged);
		Transform transform = base.transform.Find("AnimRoot");
		m_Animation = GetComponent<Animation>();
		m_AnimRoot = transform?.gameObject;
		m_Vx = transform?.Find("Text/vx")?.gameObject;
		m_HudComponent = base.transform.parent?.GetComponent<HudComponent>();
	}

	private void OnOwnerShowActiveChanged(bool _, int __)
	{
		EntityHandle entityHandle = (m_View?.userToken as IHudSysViewToken)?.owner;
		MonsterEntity monsterEntity = entityHandle?.GetEntity<MonsterEntity>();
		bool num = entityHandle != null && entityHandle.IsValid() && monsterEntity?.data != null && monsterEntity.data.controlProperty.show;
		if (m_EntityVisible != num)
		{
			Refresh();
		}
	}

	public override void OnAttachToParent(GameObject parentObj)
	{
		base.OnAttachToParent(parentObj);
		m_HudComponent = parentObj?.GetComponent<HudComponent>();
	}

	public override void Refresh()
	{
		base.Refresh();
		bool flag = false;
		EntityHandle entityHandle = (m_View?.userToken as IHudSysViewToken)?.owner;
		MonsterEntity monsterEntity = entityHandle?.GetEntity<MonsterEntity>();
		if (monsterEntity?.data != null && StoreManager.GetStore<PetStore>() != null)
		{
			flag = monsterEntity.data.SpecialTypeParam != EMonsterSpecialType.Normal;
		}
		m_View?.SetVisible(flag, WorldHudDefine.EHudHideReason.NotSpecialMonster);
		bool flag2 = entityHandle != null && entityHandle.IsValid() && monsterEntity?.data != null && monsterEntity.data.controlProperty.show;
		m_EntityVisible = flag2;
		bool flag3 = m_HudComponent == null || m_HudComponent.canvasGroup == null || m_HudComponent.canvasGroup.alpha > 0.01f;
		bool flag4 = m_View == null || m_View.DataHandler.IsActiveExceptAoi;
		bool flag5 = flag & flag2 & flag3 & flag4;
		if (m_AnimationVisible != flag5)
		{
			if (flag5)
			{
				if (m_Animation != null)
				{
					m_Animation.enabled = true;
				}
				m_AnimRoot?.SetActive(value: true);
				if (m_Animation != null && m_Animation.get_Item("anim_tag_kibo_special_show") != null)
				{
					m_Animation.get_Item("anim_tag_kibo_special_show").wrapMode = WrapMode.ClampForever;
					m_Animation.Play("anim_tag_kibo_special_show");
				}
			}
			else
			{
				m_Animation?.Stop();
				if (m_Animation != null)
				{
					m_Animation.enabled = false;
				}
				m_AnimRoot?.SetActive(value: false);
			}
			m_Vx?.SetActive(flag5);
			m_AnimationVisible = flag5;
		}
		HudSysView view = m_View;
		if (m_View == null)
		{
			return;
		}
		GameObject gameObject = view?.Gameobject;
		if (!(gameObject == null))
		{
			bool isActiveExceptAoi = view.DataHandler.IsActiveExceptAoi;
			if (gameObject.activeSelf != isActiveExceptAoi)
			{
				int arg = monsterEntity?.data.entityId ?? 0;
				int arg2 = (int)(monsterEntity?.data.SpecialTypeParam ?? EMonsterSpecialType.Normal);
				MJLog.LogError("[SpecialType][HudMismatch] uuid:{0} entityId:{1} specialType:{2} expected:{3} actual:{4}", view.Uuid, arg, arg2, isActiveExceptAoi, gameObject.activeSelf, ELogModule.EnemyGroup);
				gameObject.SetActive(isActiveExceptAoi);
				gameObject.transform.parent?.GetComponent<HudComponent>()?.RecalculateLayout();
			}
		}
	}
}
