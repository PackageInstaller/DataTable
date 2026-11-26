using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class MiniMapArrow : MonoBehaviour
{
	public RectTransform RectTransform;

	public LImage selectHero;

	public LImage hero;

	public LImage boss;

	private Vector2 hidePos = new Vector2(114514f, 1919f);

	public LImage enemy;

	public LImage solider;

	public LImage selectHeroViewPort;

	public EEntityType entityType = EEntityType.Hero;

	public void Hide()
	{
		RectTransform.position = hidePos;
	}

	public void SetHeroIcon(bool select)
	{
		selectHero.enabled = select;
		selectHeroViewPort.enabled = select;
		hero.enabled = !select;
		RectTransform.localEulerAngles = Vector3.zero;
	}

	public void DeActive()
	{
		selectHero.enabled = false;
		selectHeroViewPort.enabled = false;
		enemy.gameObject.SetActive(value: false);
		solider.gameObject.SetActive(value: false);
		boss.gameObject.SetActive(value: false);
		hero.gameObject.SetActive(value: false);
	}

	public void Set(EEntityType type)
	{
		entityType = type;
		selectHero.enabled = false;
		hero.gameObject.SetActive(type == EEntityType.Hero);
		enemy.gameObject.SetActive(value: false);
		solider.gameObject.SetActive(value: false);
		selectHeroViewPort.enabled = false;
		RectTransform.localEulerAngles = Vector3.zero;
	}

	public void SetMobs(ECampType campType)
	{
		selectHero.enabled = false;
		selectHeroViewPort.enabled = false;
		enemy.gameObject.SetActive(campType == ECampType.Monster);
		solider.gameObject.SetActive(campType != ECampType.Monster);
		boss.gameObject.SetActive(value: false);
		hero.gameObject.SetActive(value: false);
	}
}
