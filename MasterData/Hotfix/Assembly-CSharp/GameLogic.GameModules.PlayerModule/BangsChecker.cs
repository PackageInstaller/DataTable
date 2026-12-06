using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class BangsChecker : MonoBehaviour
{
	private float _fixY;

	private void Awake()
	{
		_fixY = 0f;
		if (MonoSingleton<VGMain>.Valid())
		{
			bool hasBangs = MonoSingleton<VGMain>.Get().HasBangs;
			float fixY = -120f;
			if (hasBangs)
			{
				_fixY = fixY;
			}
		}
	}

	private void Start()
	{
		RectTransform component = GetComponent<RectTransform>();
		SetTopBangs(component);
	}

	private void SetTopBangs(RectTransform rectTrans)
	{
		if (rectTrans != null)
		{
			Vector3 localPosition = rectTrans.localPosition;
			localPosition.y += _fixY;
			rectTrans.localPosition = localPosition;
		}
	}
}
