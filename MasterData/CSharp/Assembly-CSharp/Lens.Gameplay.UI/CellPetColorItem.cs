using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellPetColorItem : UIModule
{
	private const string ACTIVE_EMPTY = "activeEmpty";

	private const string ACTIVE_SHOW_ROOT = "activeShowRoot";

	private const string IMG_PET_COLOR = "imgPetColor";

	private const string ON_CLICK_BTN_SELF = "onClickBtnSelf";

	private GameObjectBinderWrapBool m_activeEmpty;

	private GameObjectBinderWrapBool m_activeShowRoot;

	private LImageBinderWrap<string> m_imgPetColor;

	private LButtonBinderWrap<UnityAction> m_onClickBtnSelf;

	private Action<int> m_onClick;

	private int m_colorId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_activeShowRoot = new GameObjectBinderWrapBool("activeShowRoot", bind);
		m_imgPetColor = new LImageBinderWrap<string>("imgPetColor", bind);
		m_onClickBtnSelf = new LButtonBinderWrap<UnityAction>("onClickBtnSelf", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_onClickBtnSelf.Add = OnColorClick;
	}

	public override void OnClose()
	{
		m_onClickBtnSelf.Remove = OnColorClick;
		base.OnClose();
	}

	private void OnColorClick()
	{
		m_onClick?.Invoke(m_colorId);
	}

	public void SetData(int colorId, Action<int> onClick = null)
	{
		m_colorId = colorId;
		m_onClick = onClick;
		bool flag = colorId >= 0;
		m_activeEmpty.Value = !flag;
		m_activeShowRoot.Value = flag;
		if (flag)
		{
			m_imgPetColor.Value = colorId.ToString();
		}
	}
}
