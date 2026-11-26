using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPamiLetterReply : UIModule
{
	private const string ON_CLICK = "on_click";

	private const string TOGGLE_ACTIVE = "toggle_active";

	private const string TXT_REPLY1 = "txt_reply1";

	private const string TXT_REPLY2 = "txt_reply2";

	protected ActionBinderWrap p_onClick;

	protected BinderWrap<bool> p_toggleActive;

	protected BinderWrap2<string> p_textReply;

	protected int p_replyId;

	public override void BindComponent()
	{
		base.BindComponent();
		p_onClick = new ActionBinderWrap("on_click", bind);
		p_toggleActive = new BinderWrap<bool>("toggle_active", bind);
		p_textReply = new BinderWrap<string>("txt_reply1", bind).AddBind("txt_reply2", bind);
	}

	public override void Created()
	{
		p_onClick += new UnityAction(OnClick);
		LButton obj = p_onClick.bindData.obj as LButton;
		obj.onPointerEnter.AddListener(OnHoverEnter);
		obj.onPointerExit.AddListener(OnHoverExit);
		obj.onSelected.AddListener(OnGamepadSelect);
		obj.onDeselected.AddListener(OnGamepadDeselect);
	}

	public override void Destroy()
	{
		p_onClick -= new UnityAction(OnClick);
		LButton obj = p_onClick.bindData.obj as LButton;
		obj.onPointerEnter.RemoveListener(OnHoverEnter);
		obj.onPointerExit.RemoveListener(OnHoverExit);
		obj.onSelected.RemoveListener(OnGamepadSelect);
		obj.onDeselected.RemoveListener(OnGamepadDeselect);
		base.Destroy();
	}

	public void Refresh(int replyId)
	{
		p_replyId = replyId;
		TDPamiLetterReply data = TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetData(replyId);
		p_textReply.value = data.choiceTitle.value;
		p_toggleActive.value = false;
	}

	private void OnHoverEnter()
	{
		p_toggleActive.value = true;
	}

	private void OnHoverExit()
	{
		p_toggleActive.value = false;
	}

	private void OnClick()
	{
		if (parent is ModulePamiLetterTextView modulePamiLetterTextView)
		{
			modulePamiLetterTextView.SendReply(p_replyId);
		}
	}

	public void OnGamepadSelect()
	{
		p_toggleActive.value = true;
	}

	public void OnGamepadDeselect()
	{
		p_toggleActive.value = false;
	}
}
