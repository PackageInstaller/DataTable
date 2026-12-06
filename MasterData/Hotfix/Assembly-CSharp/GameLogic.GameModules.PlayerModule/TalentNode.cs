using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;

namespace GameLogic.GameModules.PlayerModule;

public class TalentNode
{
	public bool Active { get; set; }

	public Buddy Owner { get; private set; }

	public GameData_Talent Data { get; private set; }

	public Skill Skill { get; private set; }

	public CharacterAttribute Attr { get; private set; } = new CharacterAttribute();

	public List<VecInt2> Cost { get; private set; } = new List<VecInt2>();

	public List<TalentNode> Parents { get; private set; } = new List<TalentNode>();

	public List<TalentNode> Children { get; private set; } = new List<TalentNode>();

	public bool Learnable
	{
		get
		{
			if (Owner == null || Data == null || Active)
			{
				return false;
			}
			bool result = true;
			if (Parents.Count > 0)
			{
				for (int i = 0; i < Parents.Count; i++)
				{
					if (!Parents.get_Item(i).Active)
					{
						result = false;
						break;
					}
				}
			}
			if (Owner.Level < Data.level)
			{
				result = false;
			}
			if (Owner.LevelBreak < Data.breakLevel)
			{
				result = false;
			}
			return result;
		}
	}

	public bool Activable
	{
		get
		{
			bool flag = true;
			PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
			for (int i = 0; i < Cost.Count; i++)
			{
				if (packageSubSystem.GetItemNumber(Cost.get_Item(i).x) < Cost.get_Item(i).y)
				{
					flag = false;
					break;
				}
			}
			return Learnable & flag;
		}
	}

	public TalentNode(Buddy owner, GameData_Talent data)
	{
		Owner = owner;
		Data = data;
		ParseCost();
		ParseAttrs();
		ParseSkill();
	}

	public void AttachParent(TalentNode node)
	{
		if (node == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < Parents.Count; i++)
		{
			if (Parents.get_Item(i).Data.ID == node.Data.ID)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Parents.Add(node);
		}
	}

	public void AttachChildren(TalentNode node)
	{
		if (node == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < Children.Count; i++)
		{
			if (Children.get_Item(i).Data.ID == node.Data.ID)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Children.Add(node);
		}
	}

	private void ParseAttrs()
	{
		if (Data == null)
		{
			return;
		}
		string[] array = Data.attr.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(';');
				if (array2.Length >= 2)
				{
					int.TryParse(array2[0], out var result);
					int.TryParse(array2[1], out var result2);
					Attr.Sum(result, result2);
				}
			}
		}
	}

	private void ParseSkill()
	{
		if (Data != null)
		{
			Skill = Owner.BindChar.SkillSystem.GetSkillById(Data.skill);
		}
	}

	private void ParseCost()
	{
		if (Data == null)
		{
			return;
		}
		Cost.Clear();
		string[] array = Data.cost.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(";");
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var result);
				int.TryParse(array2[1], out var result2);
				Cost.Add(new VecInt2(result, result2));
			}
		}
	}

	public void Dispose()
	{
		Parents.Clear();
		Parents = null;
		Children.Clear();
		Children = null;
		Owner = null;
		Data = null;
	}
}
