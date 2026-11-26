using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.Auxiliary;

[ExecuteAlways]
public class NewFaceDirection : MonoBehaviour
{
	public List<SkinnedMeshRenderer> faceRenderer;

	public Transform headBone;

	private List<Material> _matList;

	private Vector3 _forwardWS = Vector3.forward;

	private Vector3 _leftWS = Vector3.left;

	private void Update()
	{
		GetMaterials();
		GetFaceDirection();
		SetMatDirection();
	}

	private void GetMaterials()
	{
		_matList = new List<Material>();
		foreach (SkinnedMeshRenderer item in faceRenderer)
		{
			Material[] sharedMaterials = item.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (material != null)
				{
					_matList.Add(material);
				}
			}
		}
	}

	private void GetFaceDirection()
	{
		if (!(headBone == null))
		{
			_forwardWS = headBone.up;
			_leftWS = headBone.forward;
		}
	}

	private void SetMatDirection()
	{
		foreach (Material mat in _matList)
		{
			EffectUtility.SetScriptable(mat, val: true);
			EffectUtility.SetFaceDirection(mat, _forwardWS, _leftWS);
		}
	}
}
