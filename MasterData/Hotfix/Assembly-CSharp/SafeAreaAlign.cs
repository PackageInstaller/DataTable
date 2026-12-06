using Framework.Helper;
using GameLogic.UI;
using UnityEngine;

[ExecuteInEditMode]
public class SafeAreaAlign : MonoBehaviour
{
	[SerializeField]
	public UISafeAreaAlign AlignSafeArea = UISafeAreaAlign.Left;

	private Vector3 _oriLocalPosition = Vector3.zero;

	private bool _first = true;

	public void SetSafeAreaAlign()
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			if (_first)
			{
				_first = false;
				_oriLocalPosition = transform.localPosition;
			}
			else
			{
				transform.localPosition = _oriLocalPosition;
			}
			transform.localPosition += MonoSingleton<UIMgr>.Get().GetUISafeAreaOffset(AlignSafeArea);
		}
	}
}
