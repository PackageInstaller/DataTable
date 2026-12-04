using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class AttributeDetailsCommonPanelController : APanelController, IUIAnimationController
{
	private Animation _animation;

	private bool bDelay;

	private float waitRefreshTime;

	private delayRoleAttrDetailShowSignal OnRoleAttrDetailShowSignalNotify;

	private delayRefreshBDShowSignal OnRefreshBDShowSignalNotify;

	private delayBackRoleInfoSignal OnBackRoleInfoSignalNotify;

	private delaySkillDescRefreshSignal OnSkillDescRefreshSignalNotify;

	private const string Anim_In = "Ani_RoleSkillDetailsFloatingPanelController_In";

	private const string Anim_Out = "Ani_RoleSkillDetailsFloatingPanelController_Out";

	private bool bFirstActive;

	private int m_roleId;

	private int m_type;

	private Dictionary<int, int> m_dicAttribute;

	private const float KTEMPLATE_IMG_LAYOUT_HEIGHT = 28f;

	private float m_maxHeight = 560f;

	private MonoAttributeDetailsCommonPanelController monoData;

	private MonoRoleSkillDetailsFloatingPanelController monoSkillData;

	public Animation Animation => _animation;

	protected override void OnOpen()
	{
		Signals.Get<RoleAttrDetailShowSignal>().AddListener(Refresh);
		Signals.Get<BDDataInfoSignal>().AddListener(RefreshBD);
		Signals.Get<BackPackRoleInfoSignal>().AddListener(RefreshRolePanel);
		Signals.Get<SkillDescInfoSignal>().AddListener(RefreshSkillDesc);
		Signals.Get<TryCloseAttrPanelController>().AddListener(OnButtonBGClick);
		m_dicAttribute = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		_animation = GetComponentInChildren<Animation>();
		bFirstActive = true;
		AddUpdate();
	}

	protected override void OnClose()
	{
		Signals.Get<RoleAttrDetailShowSignal>().RemoveListener(Refresh);
		Signals.Get<BDDataInfoSignal>().RemoveListener(RefreshBD);
		Signals.Get<BackPackRoleInfoSignal>().RemoveListener(RefreshRolePanel);
		Signals.Get<SkillDescInfoSignal>().RemoveListener(RefreshSkillDesc);
		Signals.Get<TryCloseAttrPanelController>().RemoveListener(OnButtonBGClick);
		if (m_dicAttribute != null)
		{
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_dicAttribute);
			m_dicAttribute = null;
		}
		if (_animation != null && _animation.isPlaying)
		{
			_animation.Stop();
		}
		bFirstActive = false;
		_animation = null;
		RemoveUpdate();
		ClearAllDelay();
	}

	protected override void OnUpdate()
	{
		if (!bDelay)
		{
			return;
		}
		waitRefreshTime -= Time.time;
		if (waitRefreshTime < 0f)
		{
			if (OnRoleAttrDetailShowSignalNotify.action != null)
			{
				OnRoleAttrDetailShowSignalNotify.GetNotify();
			}
			if (OnRefreshBDShowSignalNotify.action != null)
			{
				OnRefreshBDShowSignalNotify.GetNotify();
			}
			if (OnBackRoleInfoSignalNotify.action != null)
			{
				OnBackRoleInfoSignalNotify.GetNotify();
			}
			if (OnSkillDescRefreshSignalNotify.action != null)
			{
				OnSkillDescRefreshSignalNotify.GetNotify();
			}
			if (_animation != null && !_animation.isPlaying)
			{
				PlayerAnimation("Ani_RoleSkillDetailsFloatingPanelController_In");
				bDelay = false;
			}
		}
	}

	private void Refresh(AttrDetilData roleDetailData)
	{
		if (AnimIsPlaying("Ani_RoleSkillDetailsFloatingPanelController_In"))
		{
			OnRefresh(roleDetailData);
			return;
		}
		StateRefresh();
		OnRoleAttrDetailShowSignalNotify.action = OnRefresh;
		OnRoleAttrDetailShowSignalNotify.data = roleDetailData;
	}

	private void OnRefresh(AttrDetilData roleDetailData)
	{
		m_roleId = roleDetailData.roleId;
		m_type = roleDetailData.type;
		if (m_type == 0)
		{
			if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(m_roleId, out var role))
			{
				if (role.grade == 0)
				{
					UIUtils.GetRoleInitAttribute(role.id, ref m_dicAttribute);
					RefreshAttrListItem(m_dicAttribute);
				}
				else
				{
					UIUtils.GetRoleGradeAttributeDic(role.id, role.grade, ref m_dicAttribute);
					RefreshAttrListItem(m_dicAttribute);
				}
			}
		}
		else if (m_type == 1)
		{
			PbConfigManager.GetTables().TbRoleBase.Get(m_roleId);
			int grade = (ModelFacade4All.GetModel<ModelRole>().TryGetRole(m_roleId, out var role2) ? role2.grade : 0);
			UIUtils.GetWeaponAttrWithGrad(m_roleId, grade, ref m_dicAttribute);
			RefreshAttrListItem(m_dicAttribute);
		}
		else if (m_type == 2)
		{
			int grade2 = (ModelFacade4All.GetModel<ModelRole>().TryGetRole(m_roleId, out var role3) ? role3.grade : 0);
			UIUtils.GetRoleGradeAttributeDic(m_roleId, grade2, ref m_dicAttribute);
			Dictionary<int, int> dic = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(m_roleId);
			PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0));
			UIUtils.GetWeaponAttrWithGrad(m_roleId, grade2, ref dic);
			foreach (KeyValuePair<int, int> item in dic)
			{
				m_dicAttribute.set_Item(item.Key, item.Value);
			}
			RefreshAttrListItem(m_dicAttribute);
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(dic);
		}
		OnRoleAttrDetailShowSignalNotify.Reset();
		bDelay = false;
	}

	private void RefreshAttrListItem(Dictionary<int, int> dic)
	{
		RectTransform rectTransform = monoData.listContent.transform as RectTransform;
		monoData.listContent.IdleAll();
		monoData.scrollContent.enabled = false;
		Toggle toggle = null;
		foreach (KeyValuePair<int, int> kv in dic)
		{
			if (kv.Key == 12)
			{
				continue;
			}
			GameObject gameObject = monoData.listContent.AddListItem();
			AttributeDetailsTemplateLobbyItemView itemView = gameObject.GetComponent<AttributeDetailsTemplateLobbyItemView>();
			Attribute attribute = PbConfigManager.GetTables().TbAttribute.Get(kv.Key);
			itemView.txt_attr_number.gameObject.SetActive(value: true);
			itemView.grpAttributeUp.gameObject.SetActive(value: false);
			Toggle toggle2 = itemView.toggle;
			if (toggle2 != null)
			{
				if (toggle == null)
				{
					toggle = toggle2;
				}
				toggle2.onValueChanged.RemoveAllListeners();
				toggle2.isOn = false;
				toggle2.onValueChanged.AddListener((bool bValue) =>
				{
					int key = kv.Key;
					UITextMeshPro txt_attribute_describe = itemView.txt_attribute_describe;
					float num = 0f;
					if (bValue)
					{
						txt_attribute_describe.gameObject.SetActive(value: true);
						Attribute attribute2 = PbConfigManager.GetTables().TbAttribute.Get(key);
						txt_attribute_describe.SetText((ulong)attribute2.Description.Value);
						num = LayoutUtility.GetPreferredHeight(txt_attribute_describe.rectTransform);
						itemView.img_layout.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 28f + num);
					}
					else
					{
						txt_attribute_describe.gameObject.SetActive(value: false);
						itemView.img_layout.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 28f);
					}
					itemView.rootRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 18f + itemView.content_attrubute_title.rect.height + itemView.img_layout.rect.height);
					RefreshScrollViewSize();
				});
			}
			itemView.txt_attr.SetText((ulong)attribute.Alias);
			if (m_roleId == 2001004001 && kv.Key == 1005)
			{
				itemView.txt_attr_number.SetText("∞");
			}
			else
			{
				itemView.txt_attr_number.SetText(attribute.GetTbAttrUIText(kv.Value));
			}
			UIUtils.SetImageAsync(attribute.Icon, itemView.imgIcon, small: true);
			if (itemView.img_layout != null)
			{
				itemView.txt_attribute_describe.gameObject.SetActive(value: false);
				itemView.img_layout.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 28f);
				itemView.rootRectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 18f + itemView.content_attrubute_title.rect.height + itemView.img_layout.rect.height);
			}
		}
		if (toggle != null)
		{
			toggle.isOn = true;
		}
		RefreshScrollViewSize();
		rectTransform.anchoredPosition = new Vector2(0f, 0f);
		monoData.scrollContent.enabled = true;
		RectTransform obj = monoData.scrollContent.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		obj.sizeDelta = new Vector2(obj.sizeDelta.x, rectTransform.rect.y);
	}

	private void RefreshBD(int roleid, int bdid)
	{
		if (AnimIsPlaying("Ani_RoleSkillDetailsFloatingPanelController_In"))
		{
			OnRefreshBD(roleid, bdid);
			return;
		}
		StateRefresh();
		OnRefreshBDShowSignalNotify.action = OnRefreshBD;
		OnRefreshBDShowSignalNotify.roleId = roleid;
		OnRefreshBDShowSignalNotify.bdId = bdid;
	}

	private void OnRefreshBD(int roleid, int bdid)
	{
		monoData.scrollContent.transform.parent.GetComponent<RectTransform>().localPosition = new Vector3(-58f, -308f, 0f);
		monoData.scrollContent.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(530f, 330f);
		monoData.listContent.IdleAll();
		if (PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdid).SkillGroupName.Keys.Contains(roleid))
		{
			monoData.txtTitle.SetText((ulong)PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdid).SkillGroupName.get_Item(roleid));
		}
		else
		{
			monoData.txtTitle.SetText((ulong)PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdid).SkillGroupName.get_Item(0));
		}
		GameObject gameObject = monoData.listContent.AddMultiItem("#toggle_attribute_battle");
		gameObject.GetComponent<Toggle>().isOn = true;
		if (PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdid).SkillGroupDescribe.Keys.Contains(roleid))
		{
			monoData.FindChild<UITextMeshPro>(gameObject.transform, "#txt_attribute_describe_battle").SetText((ulong)PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdid).SkillGroupDescribe.get_Item(roleid));
		}
		else
		{
			monoData.FindChild<UITextMeshPro>(gameObject.transform, "#txt_attribute_describe_battle").SetText((ulong)PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdid).SkillGroupDescribe.get_Item(0));
		}
		OnRefreshBDShowSignalNotify.Reset();
		bDelay = false;
		RefreshScrollViewSize();
	}

	private void RefreshRolePanel(WeaponPersistenceConfigComponentData data, ulong explain)
	{
		if (AnimIsPlaying("Ani_RoleSkillDetailsFloatingPanelController_In"))
		{
			OnRefreshRolePanel(data, explain);
			return;
		}
		StateRefresh();
		OnBackRoleInfoSignalNotify.action = OnRefreshRolePanel;
		OnBackRoleInfoSignalNotify.param1 = data;
		OnBackRoleInfoSignalNotify.param2 = explain;
	}

	private void OnRefreshRolePanel(WeaponPersistenceConfigComponentData data, ulong explain)
	{
		monoData.scrollContent.transform.parent.GetComponent<RectTransform>().localPosition = new Vector3(-58f, -308f, 0f);
		monoData.scrollContent.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(530f, 330f);
		monoData.listContent.IdleAll();
		GameObject gameObject = monoData.listContent.AddMultiItem("#toggle_attribute_battle");
		gameObject.GetComponent<Toggle>().isOn = true;
		monoData.txtTitle.SetText(data.MeshAssetName1P);
		monoData.FindChild<UITextMeshPro>(gameObject.transform, "#txt_attribute_describe_battle").SetText(explain);
		OnBackRoleInfoSignalNotify.Reset();
		bDelay = false;
	}

	private void RefreshScrollViewSize()
	{
		RectTransform obj = monoData.listContent.transform as RectTransform;
		LayoutRebuilder.ForceRebuildLayoutImmediate(obj);
		float size = Mathf.Min(obj.sizeDelta.y, m_maxHeight);
		(monoData.scrollContent.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
	}

	private void RefreshSkillDesc(SkillItemInfo data)
	{
		if (AnimIsPlaying("Ani_RoleSkillDetailsFloatingPanelController_In"))
		{
			OnRefreshSkillDesc(data);
			return;
		}
		StateRefresh();
		OnSkillDescRefreshSignalNotify.action = OnRefreshSkillDesc;
		OnSkillDescRefreshSignalNotify.data = data;
	}

	private void OnRefreshSkillDesc(SkillItemInfo data)
	{
		if (monoSkillData == null)
		{
			return;
		}
		monoSkillData.txtSkillName.SetText((ulong)data.skillItemBase.Name);
		monoSkillData.txtSkillLv.SetText($"LV.{data.skillItemBase.Level}");
		monoSkillData.txtSkillType.SetText((ulong)((data.skillItemBase.Type == 1) ? 728 : 729));
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoSkillData.txtSkillType.transform.parent as RectTransform);
		LocalizationManager.Instance.TryGetLanguage((ulong)data.skillItemBase.Explain.Value, out var value);
		string format = string.Join(" ", value);
		List<string> list = data.skillItemBase.Param.ConvertAll((float x) => x.ToString());
		object[] args = list.ToArray();
		string text = string.Format(format, args);
		monoSkillData.scrollTxt.itemTemplate.GetComponent<UITextMeshPro>().SetText(text);
		BaseSkillView component = monoSkillData.transSkillItemBase.GetComponent<BaseSkillView>();
		if (component != null)
		{
			component.ShowItemIcon(data, !data.isLock);
		}
		Color color = UIUtils.StringToColor((data.skillItemBase.Type == 1) ? "498292" : "272727");
		color.a = 0.5f;
		if (data.skillItemBase.Video != "")
		{
			monoSkillData.transVideo.gameObject.SetActive(value: true);
			monoSkillData.imgSkill.gameObject.SetActive(value: false);
			monoSkillData.rawimgVideo.gameObject.SetActive(value: true);
			VideoClip videoClip = AssetFacadeAdapter.LoadAsset<VideoClip>(data.skillItemBase.Video);
			if (videoClip != null)
			{
				UIVideoItem component2 = monoSkillData.rawimgVideo.GetComponent<UIVideoItem>();
				component2.SetVideoClip(videoClip);
				component2.PlayVideo(isLoop: false, hideBgm: false, () =>
				{
				});
			}
		}
		else if (data.skillItemBase.Photo != 0)
		{
			monoSkillData.transVideo.gameObject.SetActive(value: true);
			monoSkillData.imgSkill.gameObject.SetActive(value: true);
			monoSkillData.rawimgVideo.gameObject.SetActive(value: false);
			UIUtils.SetImageAsync(data.skillItemBase.Photo, monoSkillData.imgSkill);
		}
		else
		{
			monoSkillData.transVideo.gameObject.SetActive(value: false);
		}
		OnSkillDescRefreshSignalNotify.Reset();
		bDelay = false;
	}

	private void OnButtonBGClick()
	{
		Signals.Get<CloseAttributeDetailsCommonPanelController>().Dispatch(arg1: true);
		if (monoData != null)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("AttributeDetailsCommonPanelController");
		}
		if (monoSkillData != null)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleSkillDetailsFloatingPanelController");
		}
	}

	private void ClearAllDelay()
	{
		OnRoleAttrDetailShowSignalNotify.Reset();
		OnRefreshBDShowSignalNotify.Reset();
		OnBackRoleInfoSignalNotify.Reset();
		OnSkillDescRefreshSignalNotify.Reset();
	}

	private void StateRefresh()
	{
		ClearAllDelay();
		if (bFirstActive)
		{
			bFirstActive = false;
			waitRefreshTime = 0f;
			bDelay = true;
			return;
		}
		waitRefreshTime = GetAnimationClipLength("Ani_RoleSkillDetailsFloatingPanelController_Out");
		if (!AnimIsPlaying("Ani_RoleSkillDetailsFloatingPanelController_Out"))
		{
			PlayerAnimation("Ani_RoleSkillDetailsFloatingPanelController_Out");
		}
		bDelay = true;
	}

	public bool PlayerAnimation(string animationClipName)
	{
		if (Animation != null && Animation.GetClip(animationClipName) != null)
		{
			Animation.Play(animationClipName);
			return true;
		}
		return false;
	}

	public float GetAnimationClipLength(string animationClipName)
	{
		if (Animation != null && Animation.GetClip(animationClipName) != null)
		{
			if (AnimIsPlaying(animationClipName))
			{
				return Animation.GetClip(animationClipName).length - Animation.get_Item(animationClipName).time;
			}
			return Animation.GetClip(animationClipName).length;
		}
		return 0f;
	}

	public void StopAnimation(string animationName)
	{
		if (AnimIsPlaying(animationName))
		{
			Animation.Stop(animationName);
		}
	}

	public void StopAllAnimation()
	{
	}

	public bool AnimIsPlaying(string animationName)
	{
		if (Animation != null)
		{
			return Animation.IsPlaying(animationName);
		}
		return false;
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		monoData = GetComponent<MonoAttributeDetailsCommonPanelController>();
		monoSkillData = GetComponent<MonoRoleSkillDetailsFloatingPanelController>();
	}

	protected override void AddListeners()
	{
		if (monoData != null)
		{
			monoData.btnBg.onClick.AddListener(OnButtonBGClick);
		}
		if (monoSkillData != null)
		{
			monoSkillData.btnBg.onClick.AddListener(OnButtonBGClick);
		}
	}

	protected override void RemoveListeners()
	{
		if (monoData != null)
		{
			monoData.btnBg.onClick.RemoveListener(OnButtonBGClick);
		}
		if (monoSkillData != null)
		{
			monoSkillData.btnBg.onClick.RemoveListener(OnButtonBGClick);
		}
	}
}
