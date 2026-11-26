using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[ExecuteInEditMode]
public class StarColorfulPreview : MonoBehaviour
{
	private BiologyAvatar m_avatar;

	public ColorfulData colorfulData;

	private BiologyAvatar avatar => m_avatar ?? (m_avatar = GetComponentInChildren<BiologyAvatar>());

	public void OnEnable()
	{
		avatar.colorfulModel.EnableStarColorful();
	}

	private void Update()
	{
		if ((bool)m_avatar)
		{
			Preview();
		}
	}

	public void OnDisable()
	{
		avatar.colorfulModel.DisableStarColorful();
	}

	public void Preview()
	{
		avatar.colorfulModel.SetColorfulData(colorfulData);
	}

	public void SetPetColorId(int id)
	{
		colorfulData = avatar.colorfulModel.SetColorfulById(id);
	}
}
