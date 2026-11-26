using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellNestCoopCatchTeamHud : UIModule
{
	private GameObject root;

	private LTextMeshProUGUI m_Name;

	private GameObject m_buffShow;

	private RectTransform m_rectBoard;

	private GameObject m_success;

	private GameObject m_fail;

	private Animation successAnim;

	private Animation failAnim;

	private bool isDestroyed;

	public override void Created()
	{
		InitUI();
	}

	public override void Destroy()
	{
		isDestroyed = true;
		m_Name = null;
		base.Destroy();
	}

	private void InitUI()
	{
		root = bind.GetComponent<RectTransform>("root").gameObject;
		m_Name = bind.GetComponent<LTextMeshProUGUI>("txt_name");
		m_buffShow = bind.GetComponent<RectTransform>("buffShow").gameObject;
		m_success = bind.GetComponent<RectTransform>("success").gameObject;
		m_fail = bind.GetComponent<RectTransform>("fail").gameObject;
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_success.SetActive(value: false);
		m_fail.SetActive(value: false);
		successAnim = m_success.GetComponentInChildren<Animation>();
		failAnim = m_fail.GetComponentInChildren<Animation>();
	}

	public void SetVisible(bool visible)
	{
		root.SetActive(visible);
	}

	public void SetName(string name)
	{
		m_Name.text = name;
		SetVisible(visible: true);
	}

	public void SetBuffShow(bool show)
	{
		m_buffShow.SetActive(show);
	}

	public void HideAnimNode()
	{
		m_success.SetActive(value: false);
		m_fail.SetActive(value: false);
	}

	public void SetSuccess(bool success)
	{
		SetSuccessAsync(success).Forget();
	}

	private async UniTaskVoid SetSuccessAsync(bool success)
	{
		await UniTask.Delay(TDGameTable.GetDataByDefaultInt("NESTCOOP_STARLINK_HUD_WAITTIME", 0));
		if (isDestroyed)
		{
			return;
		}
		RectTransform rectTransform = root.transform as RectTransform;
		if (success)
		{
			m_success.SetActive(value: true);
			m_fail.SetActive(value: false);
			string text = "anim_diediele_perfect";
			successAnim.Play(text);
			if ((object)rectTransform != null && rectTransform.anchoredPosition.x < 0f)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Success_Left");
			}
			else
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Success_Right");
			}
			await UniTask.Delay((int)(successAnim.GetClip(text).length * 1000f));
			if (!isDestroyed)
			{
				m_success.SetActive(value: false);
			}
		}
		else
		{
			if (!m_fail.activeInHierarchy)
			{
				m_fail.SetActive(value: true);
			}
			failAnim.Play("anim_diediele_miss");
			if (rectTransform.anchoredPosition.x < 0f)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Miss_Left");
			}
			else
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_Miss_Right");
			}
		}
	}

	public void ChangePlayerState(NestCoopPlayerState state)
	{
		SetVisible(state != NestCoopPlayerState.NcpsQuit);
	}

	public void RefreshNameHUDView()
	{
		if (m_rectBoard != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBoard);
		}
	}

	public void AdjustPosByEntityId(Entity entity)
	{
		if (root == null || entity == null)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		Camera uiCamera = CameraManager.uiCamera;
		if (mainCamera == null || uiCamera == null)
		{
			return;
		}
		RectTransform rectTransform = root.transform as RectTransform;
		RectTransform rectTransform2 = rectTransform?.parent as RectTransform;
		if (!(rectTransform == null) && !(rectTransform2 == null) && entity is AliveEntity)
		{
			int unitId = IdUtility.GetUnitId(entity.data);
			if (unitId > 0)
			{
				TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
			}
			Vector3 position = (entity as AliveEntity).model.GetTransform("Head").position + new Vector3(0f, 0.5f, 0f);
			Vector3 vector = mainCamera.WorldToScreenPoint(position);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform2, vector, uiCamera, out var localPoint))
			{
				rectTransform.localPosition = localPoint;
			}
		}
	}
}
