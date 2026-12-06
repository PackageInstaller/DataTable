using UnityEngine;

namespace DarkSpace;

public class DzAnimatorDebug : MonoBehaviour
{
	private Animator IOLNINABNNA;

	public float _speed = 1f;

	private void Start()
	{
		IOLNINABNNA = gameObject.GetComponent<Animator>();
	}

	public void BOCLKFPEKMF()
	{
		IOLNINABNNA.speed = _speed;
	}
}
