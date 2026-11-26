using System.Collections;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

[RequireComponent(typeof(CharacterShadowReceiveSetter))]
public class CSRSAutoCollection : MonoBehaviour
{
	private enum CollectionMode
	{
		Normal,
		SkillCutin
	}

	private CharacterShadowReceiveSetter _setter;

	[Header("模式")]
	[SerializeField]
	private CollectionMode mode;

	[SerializeField]
	private GameObject watchingTarget;

	[SerializeField]
	private Transform timelineRoot;

	private int _lastCount = -1;

	private CharacterShadowReceiveSetter setter
	{
		get
		{
			if (!_setter)
			{
				TryGetComponent<CharacterShadowReceiveSetter>(out _setter);
			}
			return _setter;
		}
	}

	private bool modeIsNormal => mode == CollectionMode.Normal;

	private bool modeIsSkillCutin => mode == CollectionMode.SkillCutin;

	private void SetCollection()
	{
		for (int i = 0; i < watchingTarget.transform.childCount; i++)
		{
			Transform child = watchingTarget.transform.GetChild(i);
			if (!setter.characterList.Contains(child.gameObject))
			{
				setter.characterList.Add(child.gameObject);
			}
		}
		setter.GetAllMaterial();
	}

	private void Update()
	{
		if (modeIsNormal && _lastCount != watchingTarget.transform.childCount)
		{
			SetCollection();
			_lastCount = watchingTarget.transform.childCount;
		}
	}

	private IEnumerator Start()
	{
		if (modeIsNormal)
		{
			SetCollection();
		}
		if (modeIsSkillCutin)
		{
			BiologyAvatar componentInChildren = timelineRoot.parent.GetComponentInChildren<BiologyAvatar>();
			setter.characterList.Add(componentInChildren.gameObject);
			setter.GetAllMaterial();
		}
		yield return null;
	}
}
