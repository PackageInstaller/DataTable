using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCollection : UIModule
{
	public override void Created()
	{
		AddModule<ModuleCollectSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transCollect").gameObject);
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
	}

	public override void OnClose()
	{
	}
}
