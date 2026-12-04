using System.Collections.Generic;
using System.Globalization;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

internal class ClientSimulateProcessGmInstructionReliableSystem : ClientProcessReliableMsgBaseSystem<GMInstructionReliableMsg>
{
	private IGMCommandHandler _gmCommandHandler;

	private string _funcName;

	private List<string> _paramList;

	protected override bool ProcessSingleReliableMsg(GMInstructionReliableMsg requestMsg)
	{
		return true;
	}

	private bool TryParse(ref string request, ref string funcName, ref List<string> paramList)
	{
		request = request.Trim();
		if (request.Length == 0)
		{
			return false;
		}
		string[] array = request.Split(' ');
		funcName = array[0].ToLower(CultureInfo.InvariantCulture);
		if (array.Length > 1)
		{
			for (int i = 1; i < array.Length; i++)
			{
				paramList.Add(array[i]);
			}
		}
		return true;
	}
}
