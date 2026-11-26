using System.Collections.Generic;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DebugPanel : MonoBehaviour
{
	public GameObject selectNode;

	public DebugDetailPanel detailNode;

	public LButton entityItemBtn;

	public Transform node;

	public Transform scrollNode;

	public LText animationName;

	public LText animationFrame;

	public LText animationCurrentFrame;

	public GameObject animaNode;

	public LImage[] btnImgs;

	private List<LButton> m_entities = new List<LButton>();

	public LInputField gameSpeed;

	private long m_currentFrame;

	private void Start()
	{
	}

	private void OnEnable()
	{
		m_currentFrame = 0L;
	}

	private void ClearEntities()
	{
		for (int i = 0; i < m_entities.Count; i++)
		{
			Object.Destroy(m_entities.get_Item(i).gameObject);
		}
		m_entities.Clear();
	}

	public void OnEntityTypeSelected(int type)
	{
		for (int i = 0; i < btnImgs.Length; i++)
		{
			btnImgs[i].color = Color.white;
		}
		switch (type)
		{
		case 1:
			btnImgs[0].color = Color.gray;
			break;
		case 8:
			btnImgs[3].color = Color.gray;
			break;
		case 14:
			btnImgs[4].color = Color.gray;
			break;
		case 6:
			btnImgs[5].color = Color.gray;
			break;
		}
	}

	public void InitCharacterNode()
	{
	}

	private void UpdateAnimationInfo()
	{
		if (!WorldProxy.IsInitDone())
		{
			return;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.model == null)
		{
			animationName.text = "没有英雄";
			animationFrame.text = "";
			animationCurrentFrame.text = "";
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = entity.data.animator;
		if (!(animator == null))
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			animationName.text = "动画名:" + currentAnimatorStateInfo.name;
			double num = (double)currentAnimatorStateInfo.length * currentAnimatorStateInfo.normalizedTime;
			animationFrame.text = $"总帧数:{Mathf.RoundToInt(currentAnimatorStateInfo.length / (1f / 60f))}";
			if (entity.data.skillSyncInfo.skillState == ESkillStateType.None)
			{
				m_currentFrame = 0L;
			}
			m_currentFrame = ((entity.data.skillSyncInfo.curFrame <= 0) ? 0 : m_currentFrame);
			int num2 = Mathf.RoundToInt((float)num / (1f / 60f));
			string text = $"当前帧数:{(float)num / (1f / 60f)} " + "\n" + $"当前帧数取整:{num2} " + "\n" + $"当前技能帧数:{entity.data.skillSyncInfo.curFrame} " + "\n" + $"Unity帧数:{m_currentFrame} " + "\n" + $"当前deltaTime:{Time.deltaTime} " + "\n" + $"动画时间:{num} ";
			if (entity.data.skillSyncInfo.skillState == ESkillStateType.InSkill)
			{
				_ = num2;
				_ = m_currentFrame;
			}
			animationCurrentFrame.text = text;
		}
	}

	private void Update()
	{
		m_currentFrame++;
		UpdateAnimationInfo();
	}

	public void Show()
	{
		bool activeSelf = node.gameObject.activeSelf;
		node.gameObject.SetActive(!activeSelf);
		BackToSelect();
		gameSpeed.text = Time.timeScale.ToString();
		OnEntityTypeSelected(0);
	}

	public void ChangeGameSpeed()
	{
		float result = 1f;
		float.TryParse(gameSpeed.text, out result);
		Time.timeScale = result;
		WorldSceneManager.SetFrameRate(Mathf.RoundToInt(30f * Time.timeScale));
	}

	public void Hide()
	{
		node.gameObject.SetActive(value: false);
	}

	public void ShowAnimationNode()
	{
		animaNode.SetActive(!animaNode.activeSelf);
	}

	private void ShowEntity(int id)
	{
		if (EntityManager.GetEntity(id) != null)
		{
			detailNode.gameObject.SetActive(value: true);
			detailNode.Open(EntityManager.GetEntity(id));
			selectNode.SetActive(value: false);
		}
	}

	public void BackToSelect()
	{
		detailNode.entity = null;
		selectNode.SetActive(value: true);
		detailNode.Close();
		detailNode.gameObject.SetActive(value: false);
	}
}
