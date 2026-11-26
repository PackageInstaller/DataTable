using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.UI;

public class PageDragRepairData : UIOptions
{
	public EntityHandle mainEntity;

	public List<string> partNames = new List<string>();

	public string mainName;

	public float cameraDistance;

	public float dragSensitivity;

	public float magnetDistance;

	public Action onSuccess;

	public Action onClose;
}
