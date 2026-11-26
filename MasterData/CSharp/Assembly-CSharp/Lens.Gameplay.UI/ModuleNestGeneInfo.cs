using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleNestGeneInfo : UIModule
{
	private const string GO_SELF = "Go_self";

	private const string GO_LEFT = "Go_left";

	private const string GO_RIGHT = "Go_right";

	private const string BTN_CLOSE = "Btn_close";

	private GameObjectBinderWrapBool m_goSelf;

	private GameObjectBinderWrapBool m_goLeft;

	private GameObjectBinderWrapBool m_goRight;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private const string LIST_PETS = "list_pets";

	private RectTransform m_listPets;

	private ModuleNestGeneInfoList moduleNestGeneInfoList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listPets = bind.GetComponent<RectTransform>("list_pets");
		m_goSelf = new GameObjectBinderWrapBool("Go_self", bind);
		m_goLeft = new GameObjectBinderWrapBool("Go_left", bind);
		m_goRight = new GameObjectBinderWrapBool("Go_right", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("Btn_close", bind);
	}

	public override void Created()
	{
		moduleNestGeneInfoList = UIEntityRegistry.CreateAndAddEntity<ModuleNestGeneInfoList, GameObject>(m_listPets?.gameObject, this);
		bind.Get<LButton>("Btn_close")?.onClick.AddListener(Hide);
	}

	public override void Destroy()
	{
		bind.Get<LButton>("Btn_close")?.onClick.RemoveListener(Hide);
		UIEntityRegistry.ReleaseAndRemoveEntity(moduleNestGeneInfoList);
		base.Destroy();
	}

	public void InitData(LuaTable data)
	{
		moduleNestGeneInfoList?.Init(data);
	}

	public void SetPosition(Vector3 position)
	{
		gameObject.transform.localPosition = position;
	}

	public void RefreshArrow(bool left, bool right)
	{
		SetArrow(left, right);
	}

	private void SetVisible(bool visible)
	{
	}

	private void SetArrow(bool left, bool right)
	{
		GameObject gameObject = bind.Get<GameObject>("Go_right");
		if (gameObject != null)
		{
			gameObject.SetActive(right);
		}
		gameObject = bind.Get<GameObject>("Go_left");
		if (gameObject != null)
		{
			gameObject.SetActive(left);
		}
	}

	private void Hide()
	{
		SetActive(isActive: false);
	}
}
