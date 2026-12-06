using System.Collections.Generic;
using Naninovel;

public class cuGrayCharacter : Command
{
	public StringParameter characterName;

	public BooleanParameter isGray;

	public static List<string> GrayCharacterName = new List<string>();

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (characterName.HasValue)
		{
			bool flag = false;
			if (isGray.HasValue && isGray.Value)
			{
				flag = true;
			}
			if (flag)
			{
				if (!GrayCharacterName.Contains(characterName.Value))
				{
					if (cuHighlightCharacter.HighlightCharacterName.Contains(characterName.Value))
					{
						cuHighlightCharacter.HighlightCharacterName.Remove(characterName.Value);
					}
					GrayCharacterName.Add(characterName.Value);
				}
			}
			else if (GrayCharacterName.Contains(characterName.Value))
			{
				GrayCharacterName.Remove(characterName.Value);
			}
		}
		return UniTask.CompletedTask;
	}
}
