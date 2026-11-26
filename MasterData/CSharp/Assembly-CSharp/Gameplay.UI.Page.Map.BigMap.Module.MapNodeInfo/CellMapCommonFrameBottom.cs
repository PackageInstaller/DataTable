using Azur.Gameplay.UI;
using Lens.Framework.UI;
using ProximaWebSocketSharp;
using UnityEngine.Events;

namespace Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;

public class CellMapCommonFrameBottom : UIModule
{
	private const string SingleRoot = "m_singleRoot";

	private const string DoubleRoot = "m_doubleRoot";

	private const string SingleButton = "m_singleButton";

	private const string SingleText = "m_singleText";

	private const string SingleTextE = "m_singleTextE";

	private const string DoubleGoButton = "m_double_goBtn";

	private const string DoubleCancelButton = "m_double_cancelBtn";

	private const string DoubleGoText = "m_double_goTxt";

	private const string DoubleGoTextE = "m_double_goTxtE";

	private const string DoubleCancelText = "m_double_canceTxt";

	private const string DoubleCancelTextE = "m_double_canceTxtE";

	private GameObjectBinderWrapBool m_singleRoot;

	private GameObjectBinderWrapBool m_doubleRoot;

	private LButtonBinderWrap<UnityAction> m_singleButton;

	private LTextMeshProUGUIBinderWrap<string> m_singleText;

	private LTextMeshProUGUIBinderWrap<string> m_singleTextE;

	private LButtonBinderWrap<UnityAction> m_doubleGoButton;

	private LButtonBinderWrap<UnityAction> m_doubleCancelButton;

	private LTextMeshProUGUIBinderWrap<string> m_doubleGoText;

	private LTextMeshProUGUIBinderWrap<string> m_doubleGoTextE;

	private LTextMeshProUGUIBinderWrap<string> m_doubleCancelText;

	private LTextMeshProUGUIBinderWrap<string> m_doubleCancelTextE;

	private UnityAction m_primaryAction;

	private UnityAction m_secondaryAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_singleRoot = new GameObjectBinderWrapBool("m_singleRoot", bind);
		m_doubleRoot = new GameObjectBinderWrapBool("m_doubleRoot", bind);
		m_singleButton = new LButtonBinderWrap<UnityAction>("m_singleButton", bind);
		m_singleText = new LTextMeshProUGUIBinderWrap<string>("m_singleText", bind);
		m_singleTextE = new LTextMeshProUGUIBinderWrap<string>("m_singleTextE", bind);
		m_doubleGoButton = new LButtonBinderWrap<UnityAction>("m_double_goBtn", bind);
		m_doubleCancelButton = new LButtonBinderWrap<UnityAction>("m_double_cancelBtn", bind);
		m_doubleGoText = new LTextMeshProUGUIBinderWrap<string>("m_double_goTxt", bind);
		m_doubleGoTextE = new LTextMeshProUGUIBinderWrap<string>("m_double_goTxtE", bind);
		m_doubleCancelText = new LTextMeshProUGUIBinderWrap<string>("m_double_canceTxt", bind);
		m_doubleCancelTextE = new LTextMeshProUGUIBinderWrap<string>("m_double_canceTxtE", bind);
	}

	public override void Created()
	{
		m_singleButton.Add = HandlePrimaryClicked;
		m_doubleGoButton.Add = HandlePrimaryClicked;
		m_doubleCancelButton.Add = HandleSecondaryClicked;
	}

	public override void Destroy()
	{
		m_singleButton.Remove = HandlePrimaryClicked;
		m_doubleGoButton.Remove = HandlePrimaryClicked;
		m_doubleCancelButton.Remove = HandleSecondaryClicked;
		m_primaryAction = null;
		m_secondaryAction = null;
		base.Destroy();
	}

	public void SetData(MapCommonFrameBottomData data)
	{
		if (data.Layout != MapCommonFrameBottomLayout.None)
		{
			bool flag = data.Layout == MapCommonFrameBottomLayout.Single;
			m_singleRoot.Value = flag;
			m_doubleRoot.Value = !flag;
			m_singleText.Value = data.PrimaryText;
			if (!data.PrimaryTextE.IsNullOrEmpty())
			{
				m_singleTextE.Value = data.PrimaryTextE;
			}
			m_doubleGoText.Value = data.PrimaryText;
			if (!data.PrimaryTextE.IsNullOrEmpty())
			{
				m_doubleGoTextE.Value = data.PrimaryTextE;
			}
			m_doubleCancelText.Value = data.SecondaryText;
			if (!data.SecondaryTextE.IsNullOrEmpty())
			{
				m_doubleCancelTextE.Value = data.SecondaryTextE;
			}
			m_primaryAction = data.OnClickPrimary;
			m_secondaryAction = data.OnClickSecondary;
		}
		else
		{
			m_singleRoot.Value = false;
			m_doubleRoot.Value = false;
		}
	}

	private void HandlePrimaryClicked()
	{
		m_primaryAction();
	}

	private void HandleSecondaryClicked()
	{
		m_secondaryAction();
	}

	public void SetButtonsInteractable(bool interactable)
	{
		SetButtonInteractable(m_singleButton, interactable);
		SetButtonInteractable(m_doubleGoButton, interactable);
		SetButtonInteractable(m_doubleCancelButton, interactable);
	}

	private static void SetButtonInteractable(LButtonBinderWrap<UnityAction> wrap, bool interactable)
	{
		if (wrap.bindData.obj is LButton lButton)
		{
			lButton.interactable = interactable;
		}
	}
}
