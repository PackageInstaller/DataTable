using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleManyKiboAppearInfo : UIModule
{
	protected const string GO_EMPTY = "go_empty";

	protected const string GO_SHOWINFO = "go_showinfo";

	protected const string ON_CLICK_USE = "onClickUse";

	protected const string SHOWINFO_TEXT = "showinfo_text";

	protected const string ICON_KIBO = "iconKibo";

	protected const string ICON_BELL = "iconBell";

	protected const string BG = "bg";

	protected GameObjectBinderWrapBool m_goEmpty;

	protected GameObjectBinderWrapBool m_goShowinfo;

	protected LButtonBinderWrap<UnityAction> m_onClickUse;

	protected LTextMeshProUGUIBinderWrap<string> m_showinfoText;

	protected LImageBinderWrap<string> m_iconKibo;

	protected LImageBinderWrap<string> m_iconBell;

	protected LImageBinderWrap<string> m_bg;

	protected const string MODULE_ITEM_INFO_ANIMATION = "moduleItemInfoAnimation";

	protected Animation m_moduleItemInfoAnimation;

	private const string AnimModuleItemInfoIn = "anim_moduleItemInfo_in";

	private const string AnimModuleItemInfoChange = "anim_moduleItemInfo_change";

	private const string SFX_INFO_SHOW = "Play_SFX_System_UI_General_Parchment_Open_L3";

	private const string SFX_INFO_SWITCH = "Play_SFX_System_UI_QiboMassSpawn_Switch";

	private ManyKiboAppearItemData m_data;

	private Action<ManyKiboAppearItemData> m_onClickUseAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleItemInfoAnimation = bind.GetComponent<Animation>("moduleItemInfoAnimation");
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goShowinfo = new GameObjectBinderWrapBool("go_showinfo", bind);
		m_onClickUse = new LButtonBinderWrap<UnityAction>("onClickUse", bind);
		m_showinfoText = new LTextMeshProUGUIBinderWrap<string>("showinfo_text", bind);
		m_iconKibo = new LImageBinderWrap<string>("iconKibo", bind);
		m_iconBell = new LImageBinderWrap<string>("iconBell", bind);
		m_bg = new LImageBinderWrap<string>("bg", bind);
	}

	public override void Created()
	{
		m_onClickUse.Add = OnClickUse;
		SetData(null, null);
	}

	public void SetData(ManyKiboAppearItemData data, Action<ManyKiboAppearItemData> onClickUse)
	{
		m_data = data;
		m_onClickUseAction = onClickUse;
		bool flag = data != null;
		m_goEmpty.Value = !flag;
		m_goShowinfo.Value = flag;
		if (flag)
		{
			m_iconKibo.Value = data.pet.GetPetPixelIcon();
			m_iconBell.Value = data.item.icon[0];
			m_showinfoText.Value = data.item.desc.ToString();
			m_bg.Value = data.infoBg;
		}
	}

	public void PlayInAnim()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Parchment_Open_L3");
		PlayAnim("anim_moduleItemInfo_in");
	}

	public void PlayChangeAnim()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboMassSpawn_Switch");
		PlayAnim("anim_moduleItemInfo_change");
	}

	private void PlayAnim(string clipName)
	{
		m_moduleItemInfoAnimation.Stop();
		m_moduleItemInfoAnimation.Rewind(clipName);
		m_moduleItemInfoAnimation.Play(clipName);
	}

	private void OnClickUse()
	{
		m_onClickUseAction?.Invoke(m_data);
	}
}
