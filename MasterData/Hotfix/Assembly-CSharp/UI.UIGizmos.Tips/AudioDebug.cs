using System.Runtime.CompilerServices;
using UnityEngine;

namespace UI.UIGizmos.Tips;

public class AudioDebug : MonoBehaviour
{
	public TextMesh Text;

	public LineRenderer Line;

	public float Duration = 3f;

	private float LHOHBODNCDL;

	private Camera HKCJENBLAFI;

	[CompilerGenerated]
	private bool MHCGLNIGOIP__BackingField = true;

	public bool JMPMDLNJKKJ
	{
		[CompilerGenerated]
		get
		{
			return MHCGLNIGOIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHCGLNIGOIP__BackingField = value;
		}
	}

	private void Update()
	{
		if (gameObject.activeSelf && JMPMDLNJKKJ)
		{
			if (Text != null && HKCJENBLAFI != null)
			{
				Text.transform.rotation = Quaternion.LookRotation(-(HKCJENBLAFI.transform.position - Text.transform.position));
			}
			if ((LHOHBODNCDL += Time.deltaTime) >= Duration)
			{
				gameObject.SetActive(value: false);
				JMPMDLNJKKJ = false;
			}
		}
	}

	private void Start()
	{
		HKCJENBLAFI = Camera.main;
		JMPMDLNJKKJ = true;
	}

	public void Reset()
	{
		LHOHBODNCDL = 0f;
		JMPMDLNJKKJ = true;
		gameObject.SetActive(value: true);
	}
}
