using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class PopperPartySkillGetItem : UIModule
{
	private const string ACTIVE_SELECT = "activeSelect";

	private const string ON_CLICK = "onClick";

	private const string IMG_ICON = "img_icon";

	private const string UN_SELECT = "UnSelect";

	private const string IMG_ICON1 = "img_icon1";

	private GameObjectBinderWrapBool m_activeSelect;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_unSelect;

	private LImageBinderWrap<string> m_imgIcon1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_unSelect = new GameObjectBinderWrapBool("UnSelect", bind);
		m_imgIcon1 = new LImageBinderWrap<string>("img_icon1", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int skillKey)
	{
		m_unSelect.Value = true;
		m_activeSelect.Value = false;
		gameObject.GetComponent<Animation>().Rewind();
	}

	public void Select()
	{
		m_activeSelect.Value = true;
		m_unSelect.Value = false;
		gameObject.GetComponent<Animation>().Play();
	}
}
