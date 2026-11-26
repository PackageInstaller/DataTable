using System;
using Azur.Gameplay.Log;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellPipeBlock : UIModule
{
	public enum DisplayBlockType
	{
		Blank,
		Straight,
		Corner,
		T,
		Cross,
		End,
		Start
	}

	private const string BTN_CLICK = "btn_click";

	private const string RECT = "rect";

	private const string IMG_BRICK = "img_brick";

	private const string UP = "up";

	private const string RIGHT = "right";

	private const string DOWN = "down";

	private const string LEFT = "left";

	private const string SELECTED = "selected";

	private const string CONNECTION_STATE = "connectionState";

	private const string CENTER = "center";

	private const string END = "end";

	private const string START = "start";

	private const string ROOT_ANIM = "rootAnim";

	private const string CURVE_ROOT = "curveRoot";

	private LButton m_btnClick;

	private RectTransform m_rect;

	private LImage m_imgBrick;

	private Animation m_up;

	private Animation m_right;

	private Animation m_down;

	private Animation m_left;

	private RectTransform m_selected;

	private RectTransform m_connectionState;

	private Animation m_center;

	private Animation m_end;

	private RectTransform m_start;

	private Animation m_rootAnim;

	private LAnimationCurveHolder m_curveRoot;

	public PipeBlock cellBlockData;

	private string m_TextureFormatString = "Assets/Arts/UI/Page/Pipepuzzle/tex_pipepuzzle_btn_";

	private Tweener m_rotateTween;

	private bool m_isRotating;

	private bool m_isConnectedToStart;

	private bool m_isLeftConnected;

	private bool m_isRightConnected;

	private bool m_isUpConnected;

	private bool m_isDownConnected;

	private bool m_isInteractable = true;

	public Action<int, int> RotateCallBack;

	public Action<int, int> OnClickedCallBack;

	private int cx = -1;

	private int cy = -1;

	public bool CanRotate
	{
		get
		{
			if (m_isInteractable && cellBlockData != null && cellBlockData.canRotate)
			{
				return !cellBlockData.lightened;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClick = bind.GetComponent<LButton>("btn_click");
		m_rect = bind.GetComponent<RectTransform>("rect");
		m_imgBrick = bind.GetComponent<LImage>("img_brick");
		m_up = bind.GetComponent<Animation>("up");
		m_right = bind.GetComponent<Animation>("right");
		m_down = bind.GetComponent<Animation>("down");
		m_left = bind.GetComponent<Animation>("left");
		m_selected = bind.GetComponent<RectTransform>("selected");
		m_connectionState = bind.GetComponent<RectTransform>("connectionState");
		m_center = bind.GetComponent<Animation>("center");
		m_end = bind.GetComponent<Animation>("end");
		m_start = bind.GetComponent<RectTransform>("start");
		m_rootAnim = bind.GetComponent<Animation>("rootAnim");
		m_curveRoot = bind.GetComponent<LAnimationCurveHolder>("curveRoot");
	}

	public override void Created()
	{
		_ = m_isRotating;
	}

	private void OnBlockClicked(int x, int y)
	{
		if (m_isInteractable && !m_isRotating && cellBlockData != null && !cellBlockData.lightened)
		{
			if (!cellBlockData.canRotate)
			{
				OnClickedCallBack?.Invoke(x, y);
				return;
			}
			UpdateBlockRotationData(x, y, 1);
			RotateBlockView(x, y, 1);
			RotateCallBack?.Invoke(x, y);
			OnClickedCallBack?.Invoke(x, y);
		}
	}

	private void UpdateBlockRotationData(int x, int y, int deltaQuarterTurns)
	{
		if (cellBlockData != null)
		{
			int num = (cellBlockData.currentRotate + deltaQuarterTurns) % 4;
			if (num < 0)
			{
				num += 4;
			}
			cellBlockData.currentRotate = (short)num;
		}
	}

	private void RotateBlockView(int x, int y, int deltaQuarterTurns)
	{
		Rotate();
	}

	public void InitData(PipeBlock data, int cx, int cy)
	{
		cellBlockData = data;
		this.cx = cx;
		this.cy = cy;
		gameObject.name = $"CellPipeBlock_{cx}_{cy}";
		if (m_imgBrick != null)
		{
			m_imgBrick.LoadSprite(GetSpritePath() + ".png", isAtlas: false);
			if (m_imgBrick.rectTransform != null)
			{
				m_imgBrick.rectTransform.Rotate(0f, 0f, GetDisplayRotateOffset());
			}
		}
		m_btnClick.enabled = data.canRotate;
		SetSelected(selected: false);
		ResetRotation();
		InitPipeConnectionDisplay();
		if (m_btnClick != null)
		{
			m_btnClick.onClick.RemoveAllListeners();
			m_btnClick.onClick.AddListener(() =>
			{
				OnBlockClicked(cx, cy);
			});
		}
	}

	public void Submit()
	{
		OnBlockClicked(cx, cy);
	}

	private void InitPipeConnectionDisplay()
	{
		if (cellBlockData == null || m_up == null || m_right == null || m_down == null || m_left == null)
		{
			return;
		}
		int type = (int)cellBlockData.type;
		m_up.gameObject.SetActive(((type >> 3) & 1) == 1);
		m_right.gameObject.SetActive(((type >> 2) & 1) == 1);
		m_down.gameObject.SetActive(((type >> 1) & 1) == 1);
		m_left.gameObject.SetActive((type & 1) == 1);
		m_isConnectedToStart = cellBlockData.type == PipeBlockType.Start || cellBlockData.type == PipeBlockType.End;
		if (cellBlockData.type != PipeBlockType.Blank)
		{
			PlayHideEdgeEffectIfActive(m_up, "anim_pipepuzzle_line_hide");
			PlayHideEdgeEffectIfActive(m_down, "anim_pipepuzzle_line_hide");
			if (cellBlockData.type != PipeBlockType.End && cellBlockData.type != PipeBlockType.Start)
			{
				PlayHideEdgeEffectIfActive(m_center, "anim_pipepuzzle_center_hide");
				PlayHideEdgeEffectIfActive(m_right, "anim_pipepuzzle_line_hide");
				PlayHideEdgeEffectIfActive(m_left, "anim_pipepuzzle_line_hide");
			}
			m_end.gameObject.SetActive(value: false);
			m_start.gameObject.SetActive(cellBlockData.type == PipeBlockType.Start);
		}
	}

	public void ShowConnectedEffect(int x, int y, bool connected = true, bool connectedToStart = true)
	{
		int num = -1;
		if (x != 0)
		{
			num = ((x > 0) ? 2 : 0);
		}
		else if (y != 0)
		{
			num = ((y > 0) ? 1 : 3);
		}
		switch ((8 + num - cellBlockData.originalRotate - cellBlockData.currentRotate) % 4)
		{
		case 0:
			if (m_isUpConnected != connected)
			{
				m_isUpConnected = connected;
				m_up.gameObject.GetComponent<Animation>().Play(connected ? "anim_pipepuzzle_line_toshow" : "anim_pipepuzzle_line_tohide");
			}
			break;
		case 1:
			if (m_isRightConnected != connected)
			{
				m_isRightConnected = connected;
				m_right.gameObject.GetComponent<Animation>().Play(connected ? "anim_pipepuzzle_line_toshow" : "anim_pipepuzzle_line_tohide");
			}
			break;
		case 2:
			if (m_isDownConnected != connected)
			{
				m_isDownConnected = connected;
				m_down.gameObject.GetComponent<Animation>().Play(connected ? "anim_pipepuzzle_line_toshow" : "anim_pipepuzzle_line_tohide");
			}
			break;
		case 3:
			if (m_isLeftConnected != connected)
			{
				m_isLeftConnected = connected;
				m_left.gameObject.GetComponent<Animation>().Play(connected ? "anim_pipepuzzle_line_toshow" : "anim_pipepuzzle_line_tohide");
			}
			break;
		}
		if (cellBlockData.type == PipeBlockType.End)
		{
			if (connected)
			{
				m_end.Play("anim_pipepuzzle_end_show");
			}
		}
		else if (cellBlockData.type == PipeBlockType.Start)
		{
			m_start.SetActive(_active: true);
		}
		else if (m_isConnectedToStart != connectedToStart)
		{
			m_isConnectedToStart = connectedToStart;
			m_center.gameObject.GetComponent<Animation>().Play(connectedToStart ? "anim_pipepuzzle_center_toshow" : "anim_pipepuzzle_center_tohide");
		}
	}

	public void HideAllActiveConnectedEffects()
	{
		if (m_isLeftConnected)
		{
			PlayHideEdgeEffectIfActive(m_left);
			m_isLeftConnected = false;
		}
		if (m_isRightConnected)
		{
			PlayHideEdgeEffectIfActive(m_right);
			m_isRightConnected = false;
		}
		if (m_isUpConnected)
		{
			PlayHideEdgeEffectIfActive(m_up);
			m_isUpConnected = false;
		}
		if (m_isDownConnected)
		{
			PlayHideEdgeEffectIfActive(m_down);
			m_isDownConnected = false;
		}
		if (m_isConnectedToStart && cellBlockData.type != PipeBlockType.End && cellBlockData.type != PipeBlockType.Start)
		{
			PlayHideEdgeEffectIfActive(m_center, "anim_pipepuzzle_center_tohide");
			m_isConnectedToStart = false;
		}
	}

	private void PlayHideEdgeEffectIfActive(Animation edge, string animName = "anim_pipepuzzle_line_tohide")
	{
		if (!(edge == null))
		{
			if (edge != null)
			{
				edge.Play(animName);
			}
			else
			{
				MJLog.LogError("[PipeConnection] CellPipeBlock  PlayHideEdgeEffectIfActive animation is null gameObject: {0}", gameObject.name);
			}
		}
	}

	public void ResetConnectedEffect()
	{
		if (cellBlockData.type != PipeBlockType.Blank)
		{
			PlayHideEdgeEffectIfActive(m_up, "anim_pipepuzzle_line_hide");
			PlayHideEdgeEffectIfActive(m_down, "anim_pipepuzzle_line_hide");
			if (cellBlockData.type != PipeBlockType.End && cellBlockData.type != PipeBlockType.Start)
			{
				PlayHideEdgeEffectIfActive(m_left, "anim_pipepuzzle_line_hide");
				PlayHideEdgeEffectIfActive(m_center, "anim_pipepuzzle_center_hide");
				PlayHideEdgeEffectIfActive(m_right, "anim_pipepuzzle_line_hide");
			}
			if (cellBlockData.type == PipeBlockType.Start)
			{
				InitPipeConnectionDisplay();
			}
		}
	}

	public string GetSpritePath()
	{
		string text = (cellBlockData.canRotate ? "brick" : "darkbrick");
		return cellBlockData.type switch
		{
			PipeBlockType.Blank => m_TextureFormatString + text + "_blank", 
			PipeBlockType.Straight => $"{m_TextureFormatString}{text}_0{1}", 
			PipeBlockType.Corner => $"{m_TextureFormatString}{text}_0{2}", 
			PipeBlockType.T => $"{m_TextureFormatString}{text}_0{3}", 
			PipeBlockType.Cross => $"{m_TextureFormatString}{text}_0{4}", 
			PipeBlockType.End => m_TextureFormatString + text + "_end", 
			PipeBlockType.Start => m_TextureFormatString + text + "_start", 
			_ => string.Empty, 
		};
	}

	public int GetDisplayRotateOffset()
	{
		switch (cellBlockData.type)
		{
		case PipeBlockType.Corner:
			return -90;
		case PipeBlockType.End:
		case PipeBlockType.Start:
			return 180;
		case PipeBlockType.T:
			if (!cellBlockData.canRotate)
			{
				return 180;
			}
			return 0;
		default:
			return 0;
		}
	}

	public void SetConnectionStatus(bool connected)
	{
	}

	public void ResetRotation()
	{
		m_rotateTween?.Kill();
		m_rotateTween = null;
		m_isRotating = false;
		m_rect.localRotation = Quaternion.Euler(0f, 0f, -90 * cellBlockData.originalRotate);
	}

	public void SetSelected(bool selected)
	{
		if (m_selected != null)
		{
			m_selected.gameObject.SetActive(selected);
		}
	}

	public void Rotate()
	{
		AnimationCurve rotateCurve = null;
		float rotateDuration = 0.53f;
		Animation rootAnim = m_rootAnim;
		if (rootAnim != null)
		{
			rootAnim.Stop();
			rootAnim.Rewind();
			rootAnim.Play();
		}
		if (m_curveRoot != null)
		{
			LAnimationCurveHolder curveRoot = m_curveRoot;
			if (curveRoot != null && curveRoot.curves != null && curveRoot.curves.Count > 2)
			{
				rotateCurve = curveRoot.curves.get_Item(2);
			}
		}
		RectTransform rect = ((m_rect != null) ? m_rect : gameObject.GetComponent<RectTransform>());
		if (rect == null)
		{
			return;
		}
		m_rotateTween?.Kill();
		m_rotateTween = null;
		m_isRotating = true;
		Quaternion startRotation = rect.localRotation;
		if (rotateCurve != null && rotateCurve.length > 0)
		{
			float curveStartValue = rotateCurve.Evaluate(0f);
			float num = rotateCurve.Evaluate(rotateDuration);
			float curveRange = num - curveStartValue;
			bool hasValidCurveRange = Mathf.Abs(curveRange) > Mathf.Epsilon;
			m_rotateTween = DOVirtual.Float(0f, 1f, rotateDuration, (float progress) =>
			{
				float num2 = rotateCurve.Evaluate(progress * rotateDuration);
				float num3 = (hasValidCurveRange ? Mathf.Clamp01((num2 - curveStartValue) / curveRange) : progress);
				rect.localRotation = startRotation * Quaternion.Euler(0f, 0f, -90f * num3);
			}).SetEase(Ease.Linear).OnComplete(() =>
			{
				rect.localRotation = startRotation * Quaternion.Euler(0f, 0f, -90f);
				m_isRotating = false;
				m_rotateTween = null;
			});
		}
		else
		{
			m_rotateTween = rect.DOLocalRotate(new Vector3(0f, 0f, -90f), rotateDuration, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				m_isRotating = false;
				m_rotateTween = null;
			});
		}
	}

	public void SetInteractable(bool interactable)
	{
		m_isInteractable = interactable;
	}

	public void PlayEndBlockAnimation()
	{
		PlayAnimationIfExists(m_rootAnim, "anim_pipepuzzle_cell_endover");
	}

	public void PlayEndBlockCellAnimation()
	{
		PlayAnimationIfExists(m_rootAnim, "anim_pipepuzzle_cell_over");
	}

	public void PlayEndBlockConnectAnimation()
	{
		m_end.gameObject.SetActive(value: true);
		PlayAnimationIfExists(m_up, "anim_pipepuzzle_line_toshow");
	}

	private void PlayAnimationIfExists(Animation animation, string clipName)
	{
		if (!(animation == null))
		{
			animation.Play(clipName);
		}
	}
}
