using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class GuideTipPanelParameterData : IParameterData
{
	public dialogueConfig data;

	public Transform parentTrans;

	public GuideTipPanelParameterData(dialogueConfig data, Transform parentTrans)
	{
		this.data = data;
		this.parentTrans = parentTrans;
	}
}
