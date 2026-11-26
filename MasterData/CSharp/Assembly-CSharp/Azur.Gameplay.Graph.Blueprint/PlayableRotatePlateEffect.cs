using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 流动特效", 0)]
[Category("世界/玩法")]
[Description("播放流动特效")]
public class PlayableRotatePlateEffect : WorldFlowNode
{
	private static readonly int UVFlowValue = Shader.PropertyToID("_UVFlowValue");

	private static readonly int UVReverse = Shader.PropertyToID("_UVReverse");

	private MaterialPropertyBlock m_Mpb;

	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	[Name("关闭所有特效", 0)]
	public BBParameter<bool> isReset;

	[Name("关闭圈特效", 0)]
	public BBParameter<bool> circleEffectOff;

	private ValueInput<float> m_time;

	private ValueInput<bool> m_reverse;

	private FlowOutput m_FlowFail;

	protected override void RegisterPorts()
	{
		m_time = AddValueInput<float>("时间进度");
		m_reverse = AddValueInput<bool>("逆向流动");
		FlowOutput o = AddFlowOutput("out");
		m_FlowFail = AddFlowOutput("流动失败时");
		AddFlowInput("in", (Flow f) =>
		{
			if (isReset.value)
			{
				rotatePlateData.value.ResetAllEffects();
				o.Call(f);
			}
			else if (!rotatePlateData.value.isFlowing)
			{
				m_FlowFail.Call(f);
			}
			else
			{
				rotatePlateData.value.ResetCircleEffect();
				if (circleEffectOff.value)
				{
					o.Call(f);
				}
				else
				{
					float num = 1f - m_time.value;
					if (rotatePlateData.value.flowState == EFlowState.Success)
					{
						foreach (Transform centerRenderer in rotatePlateData.value.centerRenderers)
						{
							centerRenderer.gameObject.SetActive(value: true);
						}
						o.Call(f);
					}
					else
					{
						if (rotatePlateData.value.flowState == EFlowState.FoundNext)
						{
							List<MeshRenderer> list = rotatePlateData.value.blockRenderers.get_Item(rotatePlateData.value.CurrentBlock.circle).get_Item(rotatePlateData.value.CurrentBlock.originPos - 1);
							Transform transform = rotatePlateData.value.blockVFXs.get_Item(rotatePlateData.value.CurrentBlock.circle).get_Item(rotatePlateData.value.CurrentBlock.originPos - 1);
							int num2 = (m_reverse.value ? 1 : 0);
							_ = m_reverse.value;
							if (m_Mpb == null)
							{
								m_Mpb = new MaterialPropertyBlock();
							}
							m_Mpb.SetFloat(UVReverse, num2);
							m_Mpb.SetFloat(UVFlowValue, num);
							foreach (MeshRenderer item in list)
							{
								item.AZSetPropertyBlock("PlayableRotatePlateEffect", m_Mpb);
							}
							if (num > 0.45f && transform != null && !transform.gameObject.activeInHierarchy)
							{
								transform.gameObject.SetActive(value: true);
							}
						}
						o.Call(f);
					}
				}
			}
		});
	}
}
