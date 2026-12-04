using System.Collections.Generic;
using CSnap.Client;
using cfg;
using cfg.common;

namespace Model;

public class ResourceItem
{
	public int id;

	public int weaponVariantId;

	public EResourceItemType type;

	private int itemObtainId;

	public ResourceItem(int id, EResourceItemType type)
	{
		this.id = id;
		if (type == EResourceItemType.WeaponSkin)
		{
			WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(id);
			if (weaponSkin != null && weaponSkin.VariantList.Count > 0)
			{
				this.type = EResourceItemType.WeaponSkinVariant;
			}
			else
			{
				this.type = type;
			}
		}
		else
		{
			this.type = type;
		}
	}

	public ResourceItem(int itemId)
	{
		itemObtainId = itemId;
	}

	public int GetItemObtainId()
	{
		Tables tables = PbConfigManager.GetTables();
		switch (type)
		{
		case EResourceItemType.Role:
		{
			RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(id);
			if (roleBaseConfig == null || roleBaseConfig.ProductId == 0)
			{
				itemObtainId = -1;
				break;
			}
			ProductList productList = tables.TbProductList.Get(id);
			if (productList == null || productList.ItemId.Count == 0)
			{
				itemObtainId = -1;
				break;
			}
			foreach (KeyValuePair<int, int> item in productList.ItemId)
			{
				ItemsBase itemsBase = tables.TbItemsBase.Get(item.Key);
				if (itemsBase != null && itemsBase.Param1 == id)
				{
					itemObtainId = itemsBase.Id;
					break;
				}
			}
			break;
		}
		case EResourceItemType.RoleSkin:
			itemObtainId = tables.TbRoleSkin.Get(id)?.ObtainId ?? (-1);
			break;
		case EResourceItemType.WeaponSkin:
			itemObtainId = tables.TbWeaponSkin.Get(id)?.ObtainId ?? (-1);
			break;
		case EResourceItemType.WeaponSkinVariant:
		{
			WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(id);
			if (weaponSkin == null)
			{
				itemObtainId = -1;
			}
			if (weaponSkin.VariantList != null && weaponSkin.VariantList.Count > 0)
			{
				WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(weaponSkin.VariantList.get_Item(0));
				if (weaponSkinVariant != null)
				{
					itemObtainId = weaponSkinVariant.ObtainId;
				}
			}
			else
			{
				itemObtainId = weaponSkin.ObtainId;
			}
			break;
		}
		case EResourceItemType.AvatarDecoration:
			itemObtainId = tables.TbAvatarDecoration.Get(id)?.ObtainId ?? (-1);
			break;
		case EResourceItemType.TrailingEffect:
			itemObtainId = tables.TbAvatarTrailingEffect.Get(id)?.ObtainId ?? (-1);
			break;
		case EResourceItemType.Decoration:
		{
			DecorationConfig decorationConfig = tables.TbDecoration.Get(id);
			if (decorationConfig == null)
			{
				return 0;
			}
			if (decorationConfig.Condition.Length == 0 || decorationConfig.Condition[0].Length < 2 || decorationConfig.Condition[0][0] != 3)
			{
				return 0;
			}
			itemObtainId = ((decorationConfig == null) ? (-1) : decorationConfig.Condition[0][1]);
			break;
		}
		case EResourceItemType.Item:
			itemObtainId = id;
			break;
		default:
			itemObtainId = -1;
			break;
		}
		return -1;
	}

	public int GetQuality()
	{
		Tables tables = PbConfigManager.GetTables();
		switch (type)
		{
		case EResourceItemType.Role:
			return 1;
		case EResourceItemType.RoleSkin:
			return tables.TbRoleSkin.Get(id)?.Quality ?? 0;
		case EResourceItemType.WeaponSkin:
		case EResourceItemType.WeaponSkinVariant:
			return tables.TbWeaponSkin.Get(id)?.Quality ?? 0;
		case EResourceItemType.AvatarDecoration:
			return tables.TbAvatarDecoration.Get(id)?.Quality ?? 0;
		case EResourceItemType.TrailingEffect:
			return tables.TbAvatarTrailingEffect.Get(id)?.Quality ?? 0;
		case EResourceItemType.Decoration:
			return tables.TbDecoration.Get(id)?.Quality ?? 0;
		case EResourceItemType.Item:
			return tables.TbItemsBase.Get(id)?.Quality ?? 0;
		default:
			itemObtainId = -1;
			return -1;
		}
	}

	public int GetTag()
	{
		if (itemObtainId == 0)
		{
			GetItemObtainId();
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemObtainId);
		if (itemsBase == null || itemsBase.SkinLabel == 0)
		{
			return 0;
		}
		return itemsBase.SkinLabel;
	}
}
