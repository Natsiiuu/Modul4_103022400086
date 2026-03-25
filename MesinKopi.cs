using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Modul4_103022400086
{
    public class MesinKopi
    {
        public enum State { OFF, STANDBY, BREWING, MAINTENANCE}
        public State currentState;

        public MesinKopi() 
        { 
            currentState = State.OFF;
        }

        public void TeruskanTrigger(string trigger)
        {
            switch (currentState)
            {
                case State.OFF:
                    if (trigger == "POWER_ON") Transition(State.STANDBY, "Mesin off berubah menjadi Standby");
                    else InvalidTransition();
                    break;

                case State.STANDBY:
                    if (trigger == "START_BREW") Transition(State.BREWING, "Mesin Standby berubah menjadi Brewing");
                    else if (trigger == "START_MAINTENANCE") Transition(State.MAINTENANCE, "Mesin Standby berubah menjadi Maintenance");
                    else if (trigger == "POWER_OFF") Transition(State.OFF, "Mesin Standby berubah menjadi Off");
                    else InvalidTransition();
                    break;

                case State.BREWING:
                    if (trigger == "FINISH_BREW") Transition(State.STANDBY, "Mesin Brewing berubah menjadi Standby");
                    else InvalidTransition();
                    break;

                case State.MAINTENANCE:
                    if (trigger == "FINISH_MAINTENANCE") Transition(State.STANDBY, "Mesin Maintenance berubah menjadi Standby");
                    else InvalidTransition();
                    break;
            }
        }

        private void Transition(State nextState, string message) {
            currentState = nextState;
            Console.WriteLine(message);
            }

        private void InvalidTransition() {
            Console.WriteLine("Perubahan state tidak valid");
        }

    }
}
