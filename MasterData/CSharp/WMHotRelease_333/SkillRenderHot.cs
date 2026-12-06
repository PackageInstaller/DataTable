using System.Collections.Generic;
using Game.Render.skill;
using Spine;
using UnityEngine;

public class SkillRenderHot
{
	public static SkillRender CreateTimeline(BaseUnitCtrl actor, string timelineName, CallBackTimelineFinish TimeLineEventCallBack, BaseUnitCtrl target = null)
	{
		string text = "Battle/UnitSpine/" + actor.model.ModelName + "/" + timelineName + ".prefab";
		GameObject gameObject = WMResources.Load<GameObject>(text);
		if (gameObject == null)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("【Timeline缺失】" + text);
			}
			BattleUI.inst.ShowTipEditorTest(actor, "Timeline缺失：" + timelineName);
			return null;
		}
		GameObject skillTL = Object.Instantiate(gameObject);
		SkillRender skillRender = skillTL.AddComponent<SkillRender>();
		ActorSkinSync(actor, skillRender);
		skillRender.FlipAll(actor.view.GetVirtualFaceTo() == FaceTo.Left);
		Common.ChangeLayer(skillTL.transform, LayerDefine.LayerUnit);
		actor.view.AddSkillTimeline(skillTL);
		skillRender.SetEventCallBack(TimeLineEventCallBack);
		Dictionary<string, PhaseData> phaseDatas = skillRender.GetPhaseDatas();
		if (phaseDatas.Count > 1 && timelineName.StartsWith("Skill"))
		{
			WMTimer.Delay(0.5f, () =>
			{
				SetTargetPos(skillTL.transform, target);
			});
		}
		else
		{
			SetTargetPos(skillTL.transform, target);
		}
		return skillRender;
	}

	public static float PlayPhase_1(BaseUnitCtrl actor, string timelineName, BaseUnitCtrl target = null, CallBackTimelineFinish TimeLineEventCallBack = null)
	{
		SkillRender skillRender = CreateTimeline(actor, timelineName, null, target);
		if (TimeLineEventCallBack != null)
		{
			skillRender.SetEventCallBack(TimeLineEventCallBack);
		}
		float duration = skillRender.GetPhaseData("Phase_1").duration;
		WMTimer.Delay(duration, () =>
		{
			actor.view.SkillTimelineEnd();
		});
		skillRender.Play("Phase_1");
		return duration;
	}

	public static SkillRender CreateTimelineOnGrid(string modelName, string timelineName, MapGridItemCtrl gridCtrl, BaseUnitCtrl target, CallBackTimelineFinish TimeLineEventCallBack)
	{
		string text = "Battle/UnitSpine/" + modelName + "/" + timelineName + ".prefab";
		GameObject gameObject = WMResources.Load<GameObject>(text);
		if (gameObject == null)
		{
			Debug.LogError("【Timeline缺失】" + text);
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		SkillRender skillRender = gameObject2.AddComponent<SkillRender>();
		Common.ChangeLayer(gameObject2.transform, LayerDefine.LayerUnit);
		gameObject2.transform.position = MapGridLayout.inst.ToWorldPosWithHeight(gridCtrl.gridPos, offsetForZFight: true);
		skillRender.SetEventCallBack(TimeLineEventCallBack);
		SetTargetPos(gameObject2.transform, target);
		return skillRender;
	}

	public static void SetTargetOffset(Transform skillTL, GridVector startPos, GridVector endPos)
	{
		Vector3 vector = MapGridLayout.inst.ToWorldPos(endPos) - MapGridLayout.inst.ToWorldPos(startPos);
		Transform transform = skillTL.Find("TargetPos");
		if (!(transform == null))
		{
			transform.position -= vector;
		}
	}

	public static void SetTargetPos(Transform skillTL, BaseUnitCtrl target)
	{
		Transform transform = skillTL.Find("TargetPos");
		if (target == null)
		{
			transform.position = Define.HIDE_POS;
			return;
		}
		Transform anchor = target.view.unitAnchors.GetAnchor("centre");
		if (anchor != null)
		{
			transform.position = anchor.position;
		}
		else
		{
			transform.position = target.transform.position;
		}
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.name == "grid")
			{
				child.position = target.view.unitAnchors.GetGridPos();
				continue;
			}
			Transform anchor2 = target.view.unitAnchors.GetAnchor(child.name);
			if (anchor2 != null)
			{
				child.position = anchor2.position;
			}
			else if (target.view.bloodAnchor != null)
			{
				child.position = target.view.bloodAnchor.position + new Vector3(0f, 0.5f, 0f);
			}
		}
	}

	private static void ActorSkinSync(BaseUnitCtrl actor, SkillRender skillRender)
	{
		if (skillRender.spine == null || actor == null)
		{
			return;
		}
		Skeleton skeleton = skillRender.spine.skeleton;
		if (skeleton != null)
		{
			string curSkinNameBeforeTiemlinePlay = actor.view.GetCurSkinNameBeforeTiemlinePlay();
			if (!string.IsNullOrEmpty(curSkinNameBeforeTiemlinePlay))
			{
				skeleton.SetSkin(curSkinNameBeforeTiemlinePlay);
				skeleton.SetSlotsToSetupPose();
			}
		}
	}
}
