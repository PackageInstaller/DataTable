using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SBSectPlaqueStyleHallItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Selectstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dummy;

	[AutoBind("./TimeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_timeImage;

	public int m_hallId { get; private set; }

	public void UpdateView(int p1)
	{
		m_hallId = p1;
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = p1 == projectUPlayerContext.GamePlayer._0024PEe();
			bool flag2 = projectUPlayerContext.GamePlayer._0024qEe().Contains(p1);
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p2;
			if (flag2)
			{
				p2 = (flag ? "Choosen" : "Normal");
			}
			else
			{
				p2 = "Lock";
			}
			stateCtrl.SetToUIStateExtra(p2);
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(p1);
			m_timeImage.SetActiveSafely(configDataSelfBuildSectHomeStyleInfo?.IsTimeLimited() ?? false);
			SBSectHomeUIUtil.AttachHallPrefab(m_dummy, p1);
		}
	}

	public void UpdateSelect(int p1)
	{
		m_selectCtrl.SetToUIStateExtra((m_hallId != p1) ? "Normal" : "Select ");
		RedPointComponent component = gameObject.GetComponent<RedPointComponent>();
		if (component != null)
		{
			if (component.mDynamicParams == null)
			{
				component.mDynamicParams = new List<string>();
			}
			if (component.mDynamicParams.Count > 0)
			{
				component.mDynamicParams.Clear();
			}
			component.mDynamicParams.Add(m_hallId.ToString());
			component._0024nPb();
		}
	}
}
