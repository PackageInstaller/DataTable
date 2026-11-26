using UnityEngine;

namespace Lens.Gameplay.UI;

public class FilterButtonController : MonoBehaviour
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private string _onOffParameterName = "On";

	public void PlayAnimatorEnable()
	{
		if (_animator != null)
		{
			_animator.SetBool(_onOffParameterName, value: true);
		}
	}

	public void PlayAnimatorDisable()
	{
		if (_animator != null && transform.parent != null && transform.parent.gameObject.activeSelf)
		{
			_animator.SetBool(_onOffParameterName, value: false);
		}
	}

	private void OnDisable()
	{
		if (_animator != null && transform.parent != null && transform.parent.gameObject.activeSelf)
		{
			_animator.SetBool(_onOffParameterName, value: false);
		}
	}
}
