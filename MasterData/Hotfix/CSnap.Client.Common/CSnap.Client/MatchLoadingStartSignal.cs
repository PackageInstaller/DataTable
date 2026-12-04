using System;
using ProtoCsmsg;

namespace CSnap.Client;

public class MatchLoadingStartSignal : ASignal<Action, SC_AllowJoinBattle, int>
{
}
