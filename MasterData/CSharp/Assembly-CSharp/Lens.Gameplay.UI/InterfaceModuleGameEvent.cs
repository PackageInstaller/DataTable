using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI;

public interface InterfaceModuleGameEvent
{
	void SetActId(int actId, bool isRefresh);

	void SetActParam(int actParam);

	bool SetPtShopButton(int actId, int ptShopId, int currencyId);

	void OnActClicked();

	void SetImageKvBg(string imgName);

	void SetImageTitle(string imgName);

	void InitNeedHideGroupsOnShare();

	List<GameObject> GetNeedHideGroupsOnShare();

	void SetShareFunc(Action func);
}
