namespace BlackJack.ProjectU.UI;

public class EnchantmentResonanceInfoFliter
{
	public bool m_rarityAll;

	public bool m_raritySSR;

	public bool m_raritySR;

	public bool m_rarityR;

	public bool m_rarityN;

	public bool m_characterEquipAll;

	public bool m_characterCuirass;

	public bool m_characterHelmet;

	public bool m_characterHangings;

	public bool m_characterUtensil;

	public bool m_allRecipeInfo;

	public bool m_recipeMatEnough;

	public bool m_hasRecipe;

	public bool m_noReceipe;

	public void Clear()
	{
		m_rarityAll = true;
		m_raritySSR = false;
		m_raritySR = false;
		m_rarityR = false;
		m_characterEquipAll = true;
		m_characterCuirass = false;
		m_characterHelmet = false;
		m_characterHangings = false;
		m_characterUtensil = false;
		m_allRecipeInfo = true;
		m_recipeMatEnough = false;
		m_hasRecipe = false;
		m_noReceipe = false;
	}

	public EnchantmentResonanceInfoFliter()
	{
		Clear();
	}
}
