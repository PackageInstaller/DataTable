using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantEnemyListUIController : UIControllerBase
{
	[AutoBind("./MoneyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_moneyText;

	[AutoBind("./EnemyScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(OnItemInit);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		_1.AddComponent(GameObjectUtility.AddControllerToGameObject<ArrestWarrantEnemyItemUIController>(_1.obj));
	}

	public void SetInfo(List<BattleResultDataCollection.EnemyResultInfo> _1)
	{
		m_pool.ReleaseAll();
		int num = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			BattleResultDataCollection.EnemyResultInfo info = _1.get_Item(i);
			if (info.count > 0)
			{
				m_pool.FetchComponent<ArrestWarrantEnemyItemUIController>().SetInfo(info);
				num += info.count * info.perMoney;
			}
		}
		m_moneyText.text = num.ToString();
	}
}
