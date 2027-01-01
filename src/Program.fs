open ASDFcalc
open System

let help =
    "fibbo n: n번째 피보나치 수를 계산합니다.
fact n: 수 n의 팩토리얼을 계산합니다.
npr n r: n개 중 r개를 순서를 고려해서 배열하는 경우를 계산합니다.
ncr n r: n개 중 r개를 뽑는 경우를 계산합니다.
int_encode 1024/2048 msg: 숫자 msg를 RSA로 암호화하며, 이때 앞의 수는 공개키의 크기를 의미합니다.
int_decode 1024/2048 msg: 숫자 msg를 RSA로 복호화하며, 이때 앞의 수는 공개키의 크기를 의미합니다."

let matcher (cmd: string option) (arr: string array) =
    match cmd with
    | Some "help" -> printfn ""
    | Some "fibbo" when arr.Length = 2 -> PrintCli.fibbo_fact arr[1] "fibbo"
    | Some "fact" when arr.Length = 2 -> PrintCli.fibbo_fact arr[1] "fact"
    | Some "npr" when arr.Length = 3 -> PrintCli.npr_ncr arr[1] arr[2] "npr"
    | Some "int_encode" when arr.Length = 3 -> PrintCli.rsa_intprint arr[2] ("encode", arr[1])
    | Some "int_decode" when arr.Length = 3 -> PrintCli.rsa_intprint arr[2] ("decode", arr[1])
    | _ -> printfn "유효하지 않은 명령어입니다. help를 눌러 도움말을 출력하세요."

let rec mainLoop () =
    match Console.ReadLine() with
    | null ->
        printfn "오류가 발생해 프로그램을 종료합니다."
        0
    | line ->
        let input = line.Split(Array.empty<char>, StringSplitOptions.RemoveEmptyEntries)
        let command = input |> Array.tryHead |> Option.map (fun s -> s.ToLowerInvariant())

        match command with
        | Some "q" ->
            printfn "프로그램을 종료합니다."
            0
        | _ ->
            matcher command input
            mainLoop ()

[<EntryPoint>]
let main _argv =
    printfn "ASDFcalc에 오신 것을 환영합니다. help를 눌러 도움말을 출력하세요."
    mainLoop ()
