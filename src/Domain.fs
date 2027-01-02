module ASDFcalc.Domain

type rsaKeySize =
    | Bit1024
    | Bit2048

type commandList =
    | Help
    | Fibbo of int
    | Fact of int
    | Npr of n: int * r: int
    | Ncr of n: int * r: int
    | Encode of rsaKeySize * msg: int
    | Decode of rsaKeySize * msg: int
    | Prime of int
    | Quit
