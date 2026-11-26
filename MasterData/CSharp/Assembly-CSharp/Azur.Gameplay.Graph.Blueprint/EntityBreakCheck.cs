using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("检测单位是否被破坏", 0)]
[Category("世界/世界物体")]
[Description("设置单位的破坏规则，总模拟血量与受击时的降低额度，并发送模拟血量下降广播，当破坏至小<=0时")]
public class EntityBreakCheck : WorldFlowNode
{
	[Name("受击音效", 0)]
	public BBParameter<string> attackAudio;

	[Name("破碎音效", 0)]
	public BBParameter<string> breakAudio;

	[Name("媒体位置", 0)]
	public BBParameter<int> mediaPackagePos;

	[Name("持续时间", 0)]
	public float duration;

	[Name("血量列表", 0)]
	public BBParameter<string> m_hpList;

	[Name("Shark效果", 0)]
	public bool m_isShark = true;

	private int m_effectId;

	private int m_nowHpValue;

	private int m_nowStep;

	private int m_maxHp;

	private FlowInput _in;

	private FlowOutput _out;

	private FlowOutput _stepOut;

	private ValueInput<int> m_reduceNum;

	private ValueInput<int> m_nowHp;

	private ValueInput<int> m_breakStep;

	private ValueInput<bool> m_isSharkMark;

	private ValueInput<float> m_speed;

	private ValueInput<float> m_sharkDuration;

	private ValueInput<float> m_amount;

	private ValueInput<bool> m_useBlink;

	private ValueInput<string> m_blinkColor;

	private ValueInput<float> m_blinkRange;

	protected override void RegisterPorts()
	{
		AddFlowInput("Attack", OnInput);
		_out = AddFlowOutput("Attack Over");
		_stepOut = AddFlowOutput("Step Over");
		m_reduceNum = AddValueInput<int>("减血基础值");
		m_nowHp = AddValueInput<int>("当前血量");
		m_breakStep = AddValueInput<int>("当前阶段");
		m_isSharkMark = AddValueInput<bool>("闪烁与抖动参数覆盖");
		m_speed = AddValueInput<float>("抖动速度");
		m_sharkDuration = AddValueInput<float>("抖动持续时间");
		m_amount = AddValueInput<float>("抖动幅度");
		m_useBlink = AddValueInput<bool>("闪烁开启");
		m_blinkColor = AddValueInput<string>("闪烁颜色");
		m_blinkRange = AddValueInput<float>("闪烁强度");
		AddValueOutput("减血后阶段", () => m_nowStep);
		AddValueOutput("受击后血量", () => m_nowHpValue);
	}

	private void OnInput(Flow f)
	{
		List<int> spiteDictionaryData = GraphHelper.GetSpiteDictionaryData(m_hpList.value);
		m_nowHpValue = m_nowHp.value - m_reduceNum.value;
		_out.Call(f);
		if (m_nowHp.value <= 0)
		{
			_stepOut.Call(f);
			return;
		}
		if (spiteDictionaryData == null || spiteDictionaryData.Count <= 1)
		{
			_stepOut.Call(f);
		}
		else
		{
			m_maxHp = spiteDictionaryData.SafeGetData(0);
			for (int i = 0; i < spiteDictionaryData.Count; i++)
			{
				if (spiteDictionaryData.get_Item(i) >= m_nowHpValue && i > m_breakStep.value)
				{
					CreatBreakEffect();
					m_nowStep = i;
					_stepOut.Call(f);
				}
			}
		}
		if (m_nowHp.value >= 0 && m_nowHpValue <= 0)
		{
			m_nowStep++;
			_stepOut.Call(f);
		}
		EntityShakeShow();
		CreatAttackEffect();
		SendItemBreakAttackEvent();
	}

	private void EntityShakeShow()
	{
		if (!m_isShark)
		{
			return;
		}
		ComponentShake componentShake = entity.entity.transform.GetComponent(typeof(ComponentShake)) as ComponentShake;
		if (componentShake != null)
		{
			if (m_isSharkMark.value)
			{
				componentShake.speed = m_speed.value;
				componentShake.duration = m_sharkDuration.value;
				componentShake.amount = m_amount.value;
				componentShake.useBlink = m_useBlink.value;
				ColorUtility.TryParseHtmlString(StringTool.Format("#{0}", m_blinkColor.value), out var color);
				componentShake.blinkColor = color;
				componentShake.blinkRange = m_blinkRange.value;
			}
			componentShake.SetPosition();
			componentShake.triggerShake = true;
		}
	}

	private void SendItemBreakAttackEvent()
	{
	}

	private void CreatAttackEffect()
	{
		EntityHandle entityHandle = flowGraph.entity;
		Vector3 pos = entityHandle.entity.data.transform.rotation * new Vector3(0f, mediaPackagePos.value, 0f);
		m_effectId = MediaPackUtility.MediaPackPlay(attackAudio.value, entityHandle, duration, EEffectBindType.World, "", pos);
	}

	private void CreatBreakEffect()
	{
		EntityHandle entityHandle = flowGraph.entity;
		Vector3 pos = entityHandle.entity.data.transform.rotation * new Vector3(0f, mediaPackagePos.value, 0f);
		m_effectId = MediaPackUtility.MediaPackPlay(breakAudio.value, entityHandle, duration, EEffectBindType.World, "", pos);
	}
}
