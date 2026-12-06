using Framework.Helper;
using GameLogic.UI;
using UnityEngine;

[ExecuteInEditMode]
public class TransformAnchor : MonoBehaviour
{
	[SerializeField]
	public UIAnchorPosition AnchorPositon = UIAnchorPosition.MiddleCenter;

	[SerializeField]
	[HideInInspector]
	private Vector3 _offsetToAnchor = Vector3.zero;

	private float _fixY;

	private float _fixBottomY;

	public float FixY
	{
		get
		{
			if (_fixY == 0f && MonoSingleton<VGMain>.Valid())
			{
				bool hasBangs = MonoSingleton<VGMain>.Get().HasBangs;
				float num = -120f;
				if (hasBangs)
				{
					if (AnchorPositon == UIAnchorPosition.TopLeft || AnchorPositon == UIAnchorPosition.TopCenter || AnchorPositon == UIAnchorPosition.TopRight)
					{
						_fixY = num;
					}
					else if (AnchorPositon == UIAnchorPosition.TopMiddleMiddle)
					{
						_fixY = num / 2f;
					}
				}
			}
			return _fixY;
		}
	}

	public float FixBottomY
	{
		get
		{
			if (_fixBottomY == 0f && MonoSingleton<VGMain>.Valid())
			{
				bool hasBangs = MonoSingleton<VGMain>.Get().HasBangs;
				float num = 30f;
				if (hasBangs)
				{
					if (AnchorPositon == UIAnchorPosition.BottomLeft || AnchorPositon == UIAnchorPosition.BottomCenter || AnchorPositon == UIAnchorPosition.BottomRight)
					{
						_fixBottomY = num;
					}
					else if (AnchorPositon == UIAnchorPosition.BottomMiddleMiddle)
					{
						_fixBottomY = num / 2f;
					}
				}
			}
			return _fixBottomY;
		}
	}

	private void Awake()
	{
		_fixY = 0f;
		_fixBottomY = 0f;
	}

	public void SetPositionAccordingToAnchor()
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			float nGUIBaseScaleChange = MonoSingleton<UIMgr>.Get().GetNGUIBaseScaleChange();
			Vector3 vector = MonoSingleton<UIMgr>.Get().GetUIAnchorPosition(AnchorPositon) + _offsetToAnchor * nGUIBaseScaleChange;
			transform.position = new Vector3(vector.x, vector.y, transform.position.z);
			Vector3 localPosition = transform.localPosition;
			localPosition.y += FixY;
			localPosition.y += FixBottomY;
			transform.localPosition = localPosition;
		}
	}
}
