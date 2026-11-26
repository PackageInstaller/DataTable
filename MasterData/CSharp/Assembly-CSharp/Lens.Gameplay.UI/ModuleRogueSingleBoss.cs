using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRogueSingleBoss : UIModule
{
	private const string BTN_HIT = "btn_hit";

	private const string IMG_BOSS = "img_boss";

	private const string TXT_LEVEL = "txt_level";

	private const string IMG_PROP1 = "img_prop1";

	private const string IMG_PROP2 = "img_prop2";

	private const string GO_PROP1 = "go_prop1";

	private const string GO_PROP2 = "go_prop2";

	private LButtonBinderWrap<UnityAction> m_btnHit;

	private LImageBinderWrap<string> m_imgBoss;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LImageBinderWrap<string> m_imgProp1;

	private LImageBinderWrap<string> m_imgProp2;

	private GameObjectBinderWrapBool m_goProp1;

	private GameObjectBinderWrapBool m_goProp2;

	private int m_bossId;

	private int m_maxLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnHit = new LButtonBinderWrap<UnityAction>("btn_hit", bind);
		m_imgBoss = new LImageBinderWrap<string>("img_boss", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_imgProp1 = new LImageBinderWrap<string>("img_prop1", bind);
		m_imgProp2 = new LImageBinderWrap<string>("img_prop2", bind);
		m_goProp1 = new GameObjectBinderWrapBool("go_prop1", bind);
		m_goProp2 = new GameObjectBinderWrapBool("go_prop2", bind);
	}

	public override void Created()
	{
		BindUIEvents();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void BindUIEvents()
	{
		m_btnHit.Add = OpenBossDetail;
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is ModuleRogueSingleBossParams moduleRogueSingleBossParams)
		{
			m_bossId = moduleRogueSingleBossParams.bossId;
			m_maxLevel = moduleRogueSingleBossParams.maxLevel;
		}
	}

	public void RefreshUI()
	{
		if (m_bossId == 0)
		{
			return;
		}
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_bossId);
		if (!(data == default(TDEnemy)))
		{
			m_imgBoss.Value = data.avatarTexture[0];
			m_txtLevel.Value = m_maxLevel.ToString();
			List<int> element = data.element;
			m_goProp1.Value = false;
			m_goProp2.Value = false;
			if (element.Count > 0)
			{
				m_goProp1.Value = true;
				TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(0));
				m_imgProp1.Value = data2.petElem[0];
			}
			if (element.Count > 1)
			{
				m_goProp2.Value = true;
				TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(1));
				m_imgProp2.Value = data3.petElem[0];
			}
		}
	}

	private void OpenBossDetail()
	{
	}
}
