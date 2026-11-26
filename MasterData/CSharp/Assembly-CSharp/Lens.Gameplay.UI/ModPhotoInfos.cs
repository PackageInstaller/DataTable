using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CreateAssetMenu(menuName = "CreateCustomAsset/捏人头像截图配置", fileName = "ModPhotoInfos")]
public class ModPhotoInfos : ScriptableObject
{
	[Serializable]
	public class PhotoInfo
	{
		public string Name;

		public string ModDataKey;

		public Vector2 RectPos;

		public Vector2 RectSize;

		public Vector3 CameraPosMale;

		public Vector3 CameraRotMale;

		public Vector3 CameraPosFemale;

		public Vector3 CameraRotFemale;
	}

	[SerializeField]
	public PhotoInfo[] Infos;
}
