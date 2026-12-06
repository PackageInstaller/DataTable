using System.Collections.Generic;
using Naninovel;

public class cuHighlightCharacter : Command, Command.ILocalizable
{
	public StringParameter characterName;

	public BooleanParameter isHighlight;

	public static List<string> HighlightCharacterName = new List<string>();

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (characterName.HasValue)
		{
			bool flag = false;
			if (isHighlight.HasValue && isHighlight.Value)
			{
				flag = true;
			}
			if (flag)
			{
				if (!HighlightCharacterName.Contains(characterName.Value))
				{
					if (cuGrayCharacter.GrayCharacterName.Contains(characterName.Value))
					{
						cuGrayCharacter.GrayCharacterName.Remove(characterName.Value);
					}
					HighlightCharacterName.Add(characterName.Value);
				}
			}
			else if (HighlightCharacterName.Contains(characterName.Value))
			{
				HighlightCharacterName.Remove(characterName.Value);
			}
		}
		return UniTask.CompletedTask;
	}
}
